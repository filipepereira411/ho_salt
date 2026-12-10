package pt.hosalt.personagens;

import android.text.StaticLayout;

/** Um personagem do Ho salt. */
final class Bicho {

    static final int GATO = 0;
    static final int HO_SALT = 1;
    static final int COLHER = 2;
    static final int PAO = 3;
    static final int METADE = 4;
    static final int SPHYNX = 5;

    String nome;
    int tipo;
    int corCorpo;
    int corDetalhe;
    String[] falas;

    float x, y;
    float vx, vy;
    float fase;
    float tamanho;          // fração do tamanho base

    // balão de fala
    String fala;
    StaticLayout layout;
    float larguraNome;
    float alturaNome;
    float falaDur;
    long falaAte;
}
