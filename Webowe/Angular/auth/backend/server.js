const express = require('express');
const cors = require('cors');
const jwt = require('jsonwebtoken');
const bcrypt = require('bcrypt');

require('dotenv').config();
const pool = require('./db');

const app = express();
const PORT = process.env.PORT || 3000;
const SECRET_KEY = process.env.JWT_SECRET;

app.use(cors());
app.use(express.json());

async function initDatabase(){
    await pool.query(`CREATE TABLE IF NOT EXISTS users(
        id SERIAL PRIMARY KEY,
        email VARCHAR(255) unique not null,
        password_hash VARCHAR(255) not null,
        created_at TIMESTAMP default current_timestamp
        );
    `);

    const checkUser = await pool.query('SELECT id FROM users WHERE email = $1', ['admin@example.com']);
    if(checkUser.rows.length == 0){
        const hash = await bcrypt.hash('Admin123!', 10);
        await pool.query('INSERT INTO users (email, password_hash) VALUES($1, $2)', ['admin@example.com', hash]);
        console.log("Utworzono konto admina...");
    }
}

app.post('/api/register', async(req, res) => {
    const {email, password} = req.body;
    if(!email || !password){
        return res.status(400).json({message: 'Email i hasło są wymagane.'});
    }
    try{
        const passwordHash = await bcrypt.hash(password, 10);
        const result = await pool.query('INSERT INTO users (email, password_hash) VALUES ($1, $2) RETURNING id, email', [email, passwordHash]);
        console.log(passwordHash, email);
        return res.status(201).json({message : 'Użytkownik został dodany do bazy.', user : result.rows[0]});
    }catch(err){
        if(err.code === '23505'){
            return res.status(409).json({message: 'Użytkownik o takim adresie email już istnieje...'});
        }
        
        console.error(err);
        
        return res.status(500).json({message: 'Błąd wewnętrzny serwera. Wróć za chwilę...'});
    }
});

app.post('/api/login', async(req, res) => {
    const {email, password} = req.body;
    try{
        const result = await pool.query('SELECT * FROM users WHERE email = $1', [email]);
        const user = result.rows[0];
        if(!user){
            return res.status(401).json({message: 'Nieprawidłowy email lub hasło.'});
        }

        const isPasswordValid = await bcrypt.compare(password, user.password_hash);
        if(!isPasswordValid){
            return res.status(401).json({message: 'Nieprawidłowy email lub hasło.'});
        }

        const token = jwt.sign({ id: user.id, email: user.email}, SECRET_KEY, {expiresIn: '1h'});

        return res.json({token, email: user.email});
    }catch(err){
        console.error(err);
        return res.status(500).json({message: 'Błąd wewnętrzny serwera podczas logowania. Wróć za chwilę...'});
    }
});


const verifyToken = (req, res, next) => {
    const authHeader = req.headers['authorization'];
    const token = authHeader && authHeader.split(' ')[1];
    if(!token){
        return res.status(403).json({message: 'Brak tokenu.'});
    }
    jwt.verify(token, SECRET_KEY, (err, decoded) => {
        if(err){
            return res.status(401).json({message: 'Token nieprawidłowy lub wygasł'});
        }
        req.user = decoded;
        next();
    });
};

app.get('/api/profile', verifyToken, async(req, res)=>{
    try{
        const result = await pool.query('SELECT id, email, created_at FROM users WHERE id = $1', [req.user.id]);
        if(result.rows.length === 0){
            return res.status(404).json({message: 'Użytkownik nie istnieje lub nie moze zostać załadowany'});
        }
        return res.json({message: 'Witaj w profilu', user : result.rows[0]});
    }catch(err){
        console.error(err);
        return res.status(500).json({message: ' Wystąpił błąd pobierania profilu.'});
    }
});

app.get('/api/users', verifyToken, async(req, res)=>{
    try{
        const result = await pool.query('SELECT email FROM users');
        if(result.rows.length === 0){
            return res.status(404).json({message: 'Brak użytkowników w bazie.'});
        }
        return res.json({message: 'Istniejące emaile', users : result.rows});
    }catch(err){
        console.error(err);
        return res.status(500).json({message: ' Wystąpił błąd pobierania profili.'});
    }
});

app.get('/api/informations', verifyToken, async(req, res)=>{
    const {email} = req.body;
    try{
        const result = await pool.query('SELECT * FROM users WHERE email = $1', [email]);
        const user = result.rows[0];
        if(!user){
            return res.status(401).json({message: 'Brak emaila w bazie.'});
        }
        return res.json({message: 'Informacje', users : result.rows});
    }catch(err){
        console.error(err);
        return res.status(500).json({message: ' Wystąpił błąd pobierania profilu.'});
    }
});


initDatabase()
.then(() => {
    app.listen(PORT, () => {
        console.log("Serwer działa na http://localhost:3000");
    });
})
.catch((err) => {
    console.log("Nie udało się połączyc z bazą: ", err);
});