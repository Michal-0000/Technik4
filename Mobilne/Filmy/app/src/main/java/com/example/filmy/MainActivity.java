package com.example.filmy;

import android.os.Bundle;
import android.text.InputType;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.Toast;

import androidx.appcompat.app.AlertDialog;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.view.WindowCompat;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import java.util.ArrayList;
import java.util.List;

public class MainActivity extends AppCompatActivity {
    private FilmAdapter adapter;
    private Button buttonAddFilm;
    private List<Film> filmList;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        WindowCompat.enableEdgeToEdge(getWindow());
        setContentView(R.layout.activity_main);

        buttonAddFilm = findViewById(R.id.buttonAdd);
        buttonAddFilm.setOnClickListener(v -> OnAddButtonClick());
        RecyclerView rv = findViewById(R.id.recyclerView);

        rv.setLayoutManager(new LinearLayoutManager(this));
        filmList = new ArrayList<>();
        filmList.add(new Film("Interstellar", 2014, "Sci-Fi", 9.0, R.drawable.interstellar));
        filmList.add(new Film("Incepcja", 2010, "Thriller", 8.8, R.drawable.incepcja));
        filmList.add(new Film("Avatar", 2009, "Sci-Fi", 7.9, R.drawable.avatar));
        filmList.add(new Film("Titanic", 1997, "Romans", 7.9, R.drawable.titanic));
        filmList.add(new Film("Gladiator", 2000, "Historyczny", 8.5, R.drawable.gladiator));


        adapter = new FilmAdapter(filmList, new FilmAdapter.OnItemClickListener() {
            @Override
            public void onItemClick(String item) {
                Toast.makeText(MainActivity.this, "Kliknięto: " + item, Toast.LENGTH_SHORT).show();
            }

            @Override
            public void onLongClick(Film item) {
                new AlertDialog.Builder(MainActivity.this)
                        .setTitle("Usuwanie filmu")
                        .setMessage("Czy na pewno chcesz usunąć: " + item.getTytul() + "?")
                        .setPositiveButton("Tak", (dialog, which) -> {
                            int position = filmList.indexOf(item);
                            if (position != -1) {
                                filmList.remove(position);
                                adapter.notifyItemRemoved(position);
                            }
                        })
                        .setNegativeButton("Anuluj", null)
                        .show();
            }
        });
        rv.setAdapter(adapter);
    }

    public void OnAddButtonClick(){

        final EditText inputTitle = new EditText(MainActivity.this);
        inputTitle.setHint("Tytuł");
        final EditText inputYear = new EditText(MainActivity.this);
        inputYear.setInputType(InputType.TYPE_CLASS_NUMBER);
        inputYear.setHint("Rok");
        final EditText inputGatunek = new EditText(MainActivity.this);
        inputGatunek.setHint("Gatunek");
        final EditText inputOcena = new EditText(MainActivity.this);
        inputOcena.setInputType(InputType.TYPE_CLASS_NUMBER | InputType.TYPE_NUMBER_FLAG_DECIMAL);
        inputOcena.setHint("Ocena");


        LinearLayout layout = new LinearLayout(MainActivity.this);
        layout.setOrientation(LinearLayout.VERTICAL);
        layout.setPadding(50, 20, 50, 10);
        layout.addView(inputTitle);
        layout.addView(inputYear);
        layout.addView(inputGatunek);
        layout.addView(inputOcena);

        new AlertDialog.Builder(MainActivity.this)
                .setTitle("Dodaj film")
                .setView(layout)
                .setPositiveButton("Zapisz", (dialog, which) -> {
                    String newTitle = inputTitle.getText().toString().trim();
                    String yearText = inputYear.getText().toString().trim();
                    String gatunek = inputGatunek.getText().toString().trim();
                    String ocenaText = inputOcena.getText().toString().trim();

                    if (newTitle.isEmpty() || yearText.isEmpty() || gatunek.isEmpty() || ocenaText.isEmpty()) {
                        Toast.makeText(MainActivity.this, "Wypełnij wszystkie pola", Toast.LENGTH_SHORT).show();
                        return;
                    }


                    try {
                        int year = Integer.parseInt(yearText);
                        double ocena = Double.parseDouble(ocenaText);

                        if(year > 2026 || ocena > 10.0 || ocena < 0.0){
                            Toast.makeText(MainActivity.this, "Niepoprawne liczby", Toast.LENGTH_SHORT).show();

                        }
                        Film film = new Film(newTitle, year, gatunek, ocena, 0);
                        filmList.add(film);
                        adapter.notifyItemInserted(filmList.size() - 1);

                    } catch (NumberFormatException e) {
                        Toast.makeText(MainActivity.this, "Rok i ocena muszą być poprawnymi liczbami", Toast.LENGTH_SHORT).show();
                    }
                })
                .setNegativeButton("Anuluj", null)
                .show();
    }
}