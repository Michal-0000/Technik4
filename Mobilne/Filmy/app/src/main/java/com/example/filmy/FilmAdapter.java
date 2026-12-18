package com.example.filmy;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import java.util.List;

public class FilmAdapter extends RecyclerView.Adapter<FilmAdapter.FilmViewHolder> {
    private List<Film> filmData;
    private OnItemClickListener listener;

    public interface OnItemClickListener {
        void onItemClick(String item);
        void onLongClick(Film item);
    }

    public FilmAdapter(List<Film> data, OnItemClickListener listener){
        this.filmData = data;
         this.listener = listener;
    }

    public void RemoveFilm(Film film){
        filmData.remove(film);
    }


    @NonNull
    @Override
    public FilmViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View v = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_film, parent, false);
        return new FilmViewHolder(v);
    }

    @Override
    public void onBindViewHolder(@NonNull FilmViewHolder holder, int position) {
        Film film = filmData.get(position);
        holder.textTitle.setText(film.getTytul());
        holder.textDescription.setText(
                String.format("%s %s", film.getRok(), film.getGatunek())
        );
        holder.textRating.setText(
                String.format("Ocena: %s", film.getOcena())
        );
        holder.imagePoster.setImageResource(film.getObraz());
    }

    @Override
    public int getItemCount() {
        return filmData.size();
    }

    public class FilmViewHolder extends RecyclerView.ViewHolder{
        ImageView imagePoster;
        TextView textTitle;
        TextView textDescription;
        TextView textRating;

        public FilmViewHolder(View v){
            super(v);
            imagePoster = v.findViewById(R.id.imagePoster);
            textTitle = v.findViewById(R.id.textTitle);
            textDescription = v.findViewById(R.id.textDescription);
            textRating = v.findViewById(R.id.textRating);

            v.setOnClickListener(view -> {
                int position = getAdapterPosition();
                if (position != RecyclerView.NO_POSITION && listener != null) {
                    listener.onItemClick(filmData.get(position).getTytul());
                }
            });

            v.setOnLongClickListener(view -> {
                int position = getAdapterPosition();
                if (position != RecyclerView.NO_POSITION && listener != null) {
                    listener.onLongClick(filmData.get(position));
                    return true;
                }
                return false;
            });
        }
    }
}
