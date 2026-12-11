const express = require('express');
const cors = require('cors');
const jwt = require('jsonwebtoken');
const bcrypt = require('bcrypt');

require('dotenv').config();
const pool = require('./db');

const app = express();
const PORT = process.env.PORT || 3000;
const SECRET_KEY = process.env.JWT_SECRET;

app.use(cors()); // pozwolenie na łączeni z Angulara 4200
app.use(express.json()); // przesyłąnie danych w formacie JSON

// inicjowanie tabeli w Pg
async function initDatabase(){
    await pool.query(`CREATE TABLE IF NOT EXISTS users(
        id SERIAL PRIMARY KEY,
        email VARCHAR(255) unique not null,
        password_hash VARCHAR(255) not null,
        created_at TIMESTAMP default current_timestamp,
        name VARCHAR(255) not null,
        bio VARCHAR(255) not null
        );
    `);

    await pool.query(`
      ALTER TABLE users 
      ADD COLUMN IF NOT EXISTS name VARCHAR(255) NOT NULL DEFAULT 'Brak nazwy', 
      ADD COLUMN IF NOT EXISTS bio VARCHAR(255) NOT NULL DEFAULT 'Brak bio';
    `);
    
    // dodawanie admina do bazy
    const checkUser = await pool.query('SELECT id FROM users WHERE email = $1', ['admin@example.com']);
    if (checkUser.rows.length == 0){
        const hash = await bcrypt.hash('Admin123!', 10);
        await pool.query('INSERT INTO users (email, password_hash) VALUES ($1, $2)', ['admin@example.com', hash]);
        console.log("Utworzono konto admina...");
        }
}



// endpoint rejestracja użytkownika
app.post('/api/register', async(req, res) => {
    const {email, password} = req.body;
    if (!email || !password){
        return res.status(400).json({message: 'Email i hasło są wymagane.'});
    }
    try{
        const passwordHash = await bcrypt.hash(password, 10);
        const result = await pool.query('INSERT INTO users (email, password_hash) VALUES ($1, $2) RETURNING id, email', [email, passwordHash]);
        return res.status(201).json({message : 'Użytkownik został dodany do bazy.', user : result.rows[0]});
    }catch(err){
        if ( err.code ==='23505' ){ // błąd z Pg 23505 - złamanie regułu UNIQUE
            return res.status(409).json({message: 'Użytkownik o takim adresie email już istnieje....'});
        }
        console.error(err);
        return res.status(500).json({message: 'Błąd wewnętrzny serwera. Wróć za chwilę...'});
    }
});


// endpoint logowania
app.post('/api/login', async(req, res) => {
    const { email, password } = req.body;
    try{
        const result = await pool.query('SELECT * FROM users WHERE email = $1', [email]);
        const user = result.rows[0];
        if(!user){
            return res.status(401).json({message : 'Nieprawidłowy email lub hasło.'});    
        }

        const isPasswordValid = await bcrypt.compare(password, user.password_hash);
        if(!isPasswordValid){
            return res.status(401).json({message : 'Nieprawidłowy email lub hasło.'});   
        }
        
        // generowanie tokena JWT np. 1h
        const token = jwt.sign({ id: user.id, email: user.email }, SECRET_KEY, {expiresIn: '1h'});

        return res.json({token, email: user.email});
        //return res.status(200).json({message : 'Zalogowano...'});
    }catch (err){
        console.error(err);
        return res.status(500).json({message: "Bład serwera w czasie logowania. Wróć za chwilę lub skontaktuj się z administratorem."});
    }
});

// Middleware do weryfikacji tokenu JWT
const verifyToken = (req, res, next) => {
    const authHeader = req.headers['authorization'];
    const token = authHeader && authHeader.split(' ')[1]; // Bearer TOKEN
    if(!token){
        return res.status(403).json({message : 'Brak tokenu.'});
    }
    jwt.verify(token, SECRET_KEY, (err, decoded) => {
        if (err){
            return res.status(401).json({message : 'Token nieprawidłowy lub wygasł.'});
        }
        req.user = decoded;
        next();
    });
};

// endpoint do profilu 
app.get('/api/profile', verifyToken, async(req,res) =>{
    try{
        const result = await pool.query('SELECT id, email, created_at FROM users WHERE id = $1', [req.user.id]);
        if(result.rows.length === 0){
            return res.status(404).json({message : 'Użytkownik nie istnieje lub profil nie może być załadowany.'});
        }
        return res.json({message: 'Witaj w profilu. ', user : result.rows[0]});

    }catch(err){
        console.error(err);
        return res.status(500).json({message : 'Wystąpił nieoczekiwany błąd pobierania profilu.'});
    }
});

app.patch('/api/change-password', verifyToken, async(req,res)=>{
    try{
        const { password, newpassword } = req.body;
        const result = await pool.query('SELECT * FROM users WHERE id = $1', [req.user.id]);
        const user = result.rows[0];
        if(!user){
            return res.status(401).json({message : 'Błąd wczytania profilu, może token?.'});    
        }
        const isPasswordValid = await bcrypt.compare(password, user.password_hash);
        if(!isPasswordValid){
            return res.status(400).json({message : 'Nieprawidłowe hasło.'});
        }
        const passwordHash = await bcrypt.hash(newpassword, 10)
        await pool.query('UPDATE users SET password_hash = $1 WHERE id = $2', [passwordHash, req.user.id]);
        return res.status(200).json({message: 'Pomyślnie zmieniono hasło'});

    }catch(err){
        console.error(err);
        return res.status(500).json({message : 'Wystąpił nieoczekiwany błąd pobierania profilu i tworzenia hasła.'});
    }

});

app.patch('/api/profile', verifyToken, async(req,res)=>{
    try{
        const { name, bio } = req.body;
        const result = await pool.query('SELECT * FROM users WHERE id = $1', [req.user.id]);
        const user = result.rows[0];
        if(!user){
            return res.status(401).json({message : 'Błąd wczytania profilu.'});    
        }
        if(name !== undefined){
            if(name.trim() === ''){
                return req.status(400).json({message: 'Nazwa nie może być pusta'});
            }
        }
        if(bio !== undefined){
            if(bio.trim() === ''){
               return req.status(400).json({message: 'Bio nie może być puste'}); 
            }
        }
        if(bio ==undefined && name == undefined){
            return req.status(400).json({message: 'Brak danych'});
        }
        await pool.query('UPDATE users SET name = COALESCE($1, name), bio = COALESCE($2, bio) WHERE id = $3', [name, bio, req.user.id]);
        const resultnew = await pool.query('SELECT email, created_at, name, bio FROM users WHERE id = $1', [req.user.id]);
        return res.status(200).json({message: 'Pomyślnie zmieniono dane', user: resultnew.rows[0]});

    }catch(err){
        console.error(err);
        return res.status(500).json({message : 'Wystąpił nieoczekiwany błąd zmieniania danych.'});
    }

});

app.get('/api/users', verifyToken, async(req,res) =>{
    try{
        const {search} = req.query;
        if(search == undefined || search.trim() === ''){
            return req.status(400).json({message: 'Dane wyszukiwania nie mogą być puste'});
        }
        const querySearch = '%' + search + '%';
        const result = await pool.query('SELECT id, created_at, name, bio FROM users WHERE LOWER(name) LIKE LOWER($1);', [querySearch]);
        if(result.rows.length === 0){
            return res.status(204).json({message : 'Brak użytkowników.'});
        }
        return res.json({message: 'Użytkownicy: ', user : result.rows});

    }catch(err){
        console.error(err);
        return res.status(500).json({message : 'Wystąpił nieoczekiwany błąd pobierania profili.'});
    }
});

app.delete('/api/account', verifyToken, async(req,res) =>{
    try{
        const result = await pool.query('SELECT * FROM users WHERE id = $1', [req.user.id]);
        const user = result.rows[0];
        if(!user){
            return res.status(401).json({message : 'Błąd wczytania profilu.'});    
        }
        await pool.query('DELETE FROM users WHERE id = $1', [req.user.id]);
        
        return res.status(200).json({message : 'Pomyślnie usunięto.'});

    }catch(err){
        console.error(err);
        return res.status(500).json({message : 'Wystąpił nieoczekiwany błąd pobierania profilu.'});
    }
});

// inicjacja 

initDatabase()
.then(() => {
    app.listen(PORT, () => {
        console.log("Serwer działa na http://localhost:3000");
    });
})
.catch((err) => {
    console.log("Nie udało się połączyć z bazą: " , err);
});





