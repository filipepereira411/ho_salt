package pt.hosalt.personagens;

import android.content.Context;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.LinearGradient;
import android.graphics.Paint;
import android.graphics.RadialGradient;
import android.graphics.Shader;
import android.graphics.Typeface;
import android.text.Layout;
import android.text.StaticLayout;
import android.text.TextPaint;
import android.view.MotionEvent;
import android.view.View;

import java.util.ArrayList;
import java.util.Locale;
import java.util.Random;

/** A cena: fundo, física dos personagens, balões de fala e toque. */
final class Palco extends View implements Runnable {

    private final ArrayList<Bicho> bichos = new ArrayList<Bicho>();
    private final Random rnd = new Random();

    private final Paint ceu = new Paint();
    private final Paint brilho = new Paint(Paint.ANTI_ALIAS_FLAG);
    private final Paint balaoFundo = new Paint(Paint.ANTI_ALIAS_FLAG);
    private final Paint balaoBorda = new Paint(Paint.ANTI_ALIAS_FLAG);
    private final Paint balaoPonta = new Paint(Paint.ANTI_ALIAS_FLAG);
    private final TextPaint texto = new TextPaint(Paint.ANTI_ALIAS_FLAG);
    private final TextPaint textoNome = new TextPaint(Paint.ANTI_ALIAS_FLAG);
    private final TextPaint dica = new TextPaint(Paint.ANTI_ALIAS_FLAG);

    private float densidade;

    private float dedoX, dedoY;
    private float toqueX, toqueY;
    private boolean temDedo;
    private boolean arrastou;
    private long toqueAnterior;

    private boolean aCorrer;
    private long ultimoQuadro;
    private long inicio;
    private long proximaFala;

    private float alfaDica = 1f;

    Palco(Context ctx) {
        super(ctx);
        densidade = getResources().getDisplayMetrics().density;

        texto.setTypeface(Typeface.create(Typeface.SANS_SERIF, Typeface.NORMAL));
        texto.setTextSize(dp(13.5f));
        texto.setAntiAlias(true);

        textoNome.setTypeface(Typeface.create(Typeface.SANS_SERIF, Typeface.BOLD));
        textoNome.setTextSize(dp(10.5f));
        textoNome.setAntiAlias(true);
        textoNome.setLetterSpacing(0.06f);

        dica.setTypeface(Typeface.create(Typeface.SANS_SERIF, Typeface.NORMAL));
        dica.setTextSize(dp(13f));
        dica.setAntiAlias(true);

        balaoFundo.setStyle(Paint.Style.FILL);
        balaoBorda.setStyle(Paint.Style.STROKE);
        balaoBorda.setStrokeWidth(dp(1.4f));
        balaoBorda.setColor(Color.rgb(203, 213, 225));
        balaoPonta.setStyle(Paint.Style.FILL);

        brilho.setStyle(Paint.Style.FILL);
        brilho.setShader(new RadialGradient(0, 0, dp(230),
                Color.argb(46, 56, 189, 248), Color.TRANSPARENT, Shader.TileMode.CLAMP));

        criarElenco();
        inicio = System.nanoTime();
        ultimoQuadro = inicio;
        proximaFala = inicio + 7000L * 1000000L;
    }

    // ---------------- ciclo de vida ----------------
    void retomar() {
        if (aCorrer) return;
        aCorrer = true;
        ultimoQuadro = System.nanoTime();
        postOnAnimation(this);
    }

    void parar() {
        aCorrer = false;
        removeCallbacks(this);
    }

    @Override
    public void run() {
        if (!aCorrer) return;
        long agora = System.nanoTime();
        float dt = (agora - ultimoQuadro) / 1000000000f;
        ultimoQuadro = agora;
        if (dt > 0.05f) dt = 0.05f;
        if (dt < 0.001f) dt = 0.001f;

        float t = (agora - inicio) / 1000000000f;
        atualizar(dt, t, agora);
        invalidate();
        postOnAnimation(this);
    }

    // ---------------- elenco ----------------
    private void criarElenco() {
        bicho("Ho salt", Bicho.HO_SALT, 30, 41, 59, 56, 189, 248, 1.0f,
                "Sou o Ho salt: cabeça de cristal de sal, gatos por todo o lado.",
                "Não corras com a colher. A sério.",
                "Os gatos fugiram outra vez.",
                "Novo curta no canal @ho_salt!",
                "Esta colher vai partir a loiça toda.");

        bicho("Curry", Bicho.GATO, 246, 173, 85, 255, 224, 178, 1.0f,
                "Miau! Sou o Curry, chego sempre primeiro.",
                "Cheira a curry? Sou eu.",
                "Vamos dançar?",
                "Tenho fome. Sempre.");

        bicho("Sig", Bicho.GATO, 160, 174, 192, 226, 232, 240, 0.95f,
                "Sou o Sig. Observo tudo em silêncio.",
                "Miau baixinho.",
                "Prefiro o canto do sofá.");

        bicho("Amogus", Bicho.GATO, 113, 128, 150, 203, 213, 225, 0.95f,
                "Sou o Amogus. Não sou suspeito.",
                "Dança em grupo? Conte comigo.",
                "A Maya dança melhor do que eu.");

        bicho("Salgu", Bicho.SPHYNX, 246, 135, 179, 251, 207, 232, 0.92f,
                "Salgu quer dizer alperce em coreano.",
                "Sem pelo, mas com muito frio.",
                "Toca-me no ecrã e eu falo.");

        bicho("Loaf", Bicho.PAO, 214, 158, 46, 246, 224, 168, 0.92f,
                "Vou transformar-me em pão de forma.",
                "Zzz... acorda-me quando houver atum.",
                "Pão. É isso.");

        bicho("Half", Bicho.METADE, 26, 32, 44, 240, 244, 248, 0.92f,
                "Metade preto, metade branco, metade sério.",
                "Já usei a colher. Não recomendo.",
                "Sou a Half. Literalmente.");

        bicho("Maya", Bicho.GATO, 226, 232, 240, 255, 255, 255, 0.95f,
                "Sou a Maya. Gosto de dançar em grupo.",
                "Miau com estilo.",
                "O Amogus desafina.");

        bicho("Spoon", Bicho.COLHER, 203, 213, 225, 226, 232, 240, 0.95f,
                "Tlim! Ouviu-se um prato a partir.",
                "Salto. Parto. Faço música.",
                "Sou uma colher. Não sou um gato.",
                "Rush E, versão colher.",
                "O Ho salt tem medo de mim.");
    }

    private void bicho(String nome, int tipo, int r, int g, int b, int dr, int dg, int db,
                       float tamanho, String... falas) {
        Bicho x = new Bicho();
        x.nome = nome;
        x.tipo = tipo;
        x.corCorpo = Color.rgb(r, g, b);
        x.corDetalhe = Color.rgb(dr, dg, db);
        x.tamanho = tamanho;
        x.falas = falas;
        x.fase = (float) (rnd.nextDouble() * Math.PI * 2);
        bichos.add(x);
    }

    // ---------------- dimensões ----------------
    @Override
    protected void onSizeChanged(int w, int h, int antesW, int antesH) {
        super.onSizeChanged(w, h, antesW, antesH);

        ceu.setShader(new LinearGradient(0, 0, 0, h,
                Color.rgb(9, 16, 28), Color.rgb(26, 39, 62), Shader.TileMode.CLAMP));

        if (!temDedo || antesW == 0 || antesH == 0) {
            dedoX = w * 0.5f;
            dedoY = h * 0.55f;
            temDedo = true;

            for (int i = 0; i < bichos.size(); i++) {
                Bicho x = bichos.get(i);
                float ang = x.fase;
                x.x = dedoX + (float) Math.cos(ang) * dp(30 + i * 10);
                x.y = dedoY + (float) Math.sin(ang) * dp(24 + i * 8);
            }
        }
        invalidate();
    }

    // ---------------- física ----------------
    private void atualizar(float dt, float t, long agora) {
        float larg = getWidth();
        float alt = getHeight();
        float margem = dp(44);

        for (int i = 0; i < bichos.size(); i++) {
            Bicho x = bichos.get(i);

            float ang = x.fase + t * 0.32f;
            float raio = dp(24 + i * 9);
            float alvoX = dedoX + (float) Math.cos(ang) * raio;
            float alvoY = dedoY + (float) Math.sin(ang) * raio * 0.75f;

            float k = 52f, amort = 6.4f;
            x.vx += (alvoX - x.x) * k * dt;
            x.vy += (alvoY - x.y) * k * dt;
            x.vx -= x.vx * amort * dt;
            x.vy -= x.vy * amort * dt;
            x.x += x.vx * dt;
            x.y += x.vy * dt;

            if (x.x < margem) { x.x = margem; x.vx *= -0.3f; }
            if (x.x > larg - margem) { x.x = larg - margem; x.vx *= -0.3f; }
            if (x.y < margem + dp(26)) { x.y = margem + dp(26); x.vy *= -0.3f; }
            if (x.y > alt - margem) { x.y = alt - margem; x.vy *= -0.3f; }

            // a fala termina sozinha
            if (x.fala != null && agora > x.falaAte) {
                x.fala = null;
                x.layout = null;
            }
        }

        if (agora > proximaFala) {
            falar(bichos.get(rnd.nextInt(bichos.size())));
            proximaFala = agora + (long) (11000 + rnd.nextInt(9000)) * 1000000L;
        }

        if (t > 7f) alfaDica = Math.max(0f, alfaDica - dt * 0.9f);
    }

    // ---------------- desenho ----------------
    @Override
    protected void onDraw(Canvas c) {
        c.drawRect(0, 0, getWidth(), getHeight(), ceu);

        int guardar = c.save();
        c.translate(dedoX, dedoY);
        c.drawCircle(0, 0, dp(230), brilho);
        c.restoreToCount(guardar);

        float s = Math.min(getWidth(), getHeight()) / 12f;

        for (int i = 0; i < bichos.size(); i++) {
            Bicho x = bichos.get(i);
            float bob = (float) Math.sin((System.nanoTime() - inicio) / 1000000000f * 2.6f + x.fase) * dp(2.2f);
            Desenho.criatura(c, x, s * x.tamanho, bob);
        }

        for (int i = 0; i < bichos.size(); i++) {
            desenharBalao(c, bichos.get(i));
        }

        if (alfaDica > 0.01f) {
            int alfa = (int) (255 * alfaDica);
            dica.setColor(Color.argb(alfa, 226, 232, 240));
            String linha1 = "Arrasta o dedo — os 9 seguem-te";
            String linha2 = "Toca num deles para falar · duplo toque abre o canal";
            c.drawText(linha1, (getWidth() - dica.measureText(linha1)) / 2f, dp(34), dica);
            dica.setColor(Color.argb((int) (alfa * 0.65f), 148, 163, 184));
            c.drawText(linha2, (getWidth() - dica.measureText(linha2)) / 2f, dp(54), dica);
        }
    }

    private void desenharBalao(Canvas c, Bicho x) {
        if (x.fala == null || x.layout == null) return;

        long agora = System.nanoTime();
        float falta = (x.falaAte - agora) / 1000000000f;
        if (falta <= 0f) { x.fala = null; x.layout = null; return; }

        float usado = x.falaDur - falta;
        float alfa = Math.min(1f, Math.min(usado / 0.18f, falta / 0.45f));
        if (alfa < 0f) alfa = 0f;
        if (alfa > 1f) alfa = 1f;
        int a = (int) (255 * alfa);

        float pad = dp(10);
        float larg = Math.max(x.layout.getWidth(), x.larguraNome) + pad * 2;
        float altura = x.layout.getHeight() + pad * 2 + x.alturaNome;
        float largTela = getWidth();
        float altTela = getHeight();

        float esq = x.x - larg / 2f;
        float topo = x.y - dp(52) - altura - dp(8);
        boolean porBaixo = topo < dp(70);
        if (porBaixo) topo = x.y + dp(34);
        if (esq < dp(8)) esq = dp(8);
        if (esq + larg > largTela - dp(8)) esq = largTela - dp(8) - larg;
        if (topo + altura > altTela - dp(14)) topo = altTela - dp(14) - altura;
        if (topo < dp(70)) topo = dp(70);

        float raio = dp(12);
        balaoFundo.setColor(Color.argb((int) (a * 0.97f), 255, 255, 255));
        c.drawRoundRect(esq, topo, esq + larg, topo + altura, raio, raio, balaoFundo);
        balaoBorda.setColor(Color.argb((int) (a * 0.9f), 148, 163, 184));
        c.drawRoundRect(esq, topo, esq + larg, topo + altura, raio, raio, balaoBorda);

        // ponta do balão virada para o personagem
        float px = Math.max(esq + dp(16), Math.min(esq + larg - dp(16), x.x));
        android.graphics.Path ponta = new android.graphics.Path();
        balaoPonta.setColor(Color.argb(a, 255, 255, 255));
        if (porBaixo) {
            ponta.moveTo(px - dp(7), topo + 1);
            ponta.lineTo(px + dp(7), topo + 1);
            ponta.lineTo(px, topo - dp(8));
        } else {
            ponta.moveTo(px - dp(7), topo + altura - 1);
            ponta.lineTo(px + dp(7), topo + altura - 1);
            ponta.lineTo(px, topo + altura + dp(8));
        }
        ponta.close();
        c.drawPath(ponta, balaoPonta);

        textoNome.setColor(Color.argb(a, 67, 56, 202));
        c.drawText(x.nome.toUpperCase(Locale.ROOT), esq + pad, topo + pad + x.alturaNome - dp(3), textoNome);

        int g = c.save();
        c.translate(esq + pad, topo + pad + x.alturaNome);
        texto.setColor(Color.argb(a, 15, 23, 42));
        x.layout.draw(c);
        c.restoreToCount(g);
    }

    // ---------------- toque ----------------
    @Override
    public boolean onTouchEvent(MotionEvent e) {
        int acao = e.getActionMasked();

        if (acao == MotionEvent.ACTION_DOWN || acao == MotionEvent.ACTION_POINTER_DOWN) {
            dedoX = e.getX();
            dedoY = e.getY();
            toqueX = dedoX;
            toqueY = dedoY;
            arrastou = false;
            temDedo = true;
            return true;
        }

        if (acao == MotionEvent.ACTION_MOVE) {
            dedoX = e.getX();
            dedoY = e.getY();
            if (Math.abs(dedoX - toqueX) + Math.abs(dedoY - toqueY) > dp(18)) arrastou = true;
            return true;
        }

        if (acao == MotionEvent.ACTION_UP) {
            if (!arrastou) tocar(dedoX, dedoY);
            return true;
        }

        return true;
    }

    private void tocar(float x, float y) {
        long agora = System.nanoTime();
        boolean duplo = (agora - toqueAnterior) < 340L * 1000000L;
        toqueAnterior = agora;

        if (duplo) {
            if (getContext() instanceof MainActivity) ((MainActivity) getContext()).abrirCanal();
            return;
        }

        Bicho perto = null;
        float melhor = Float.MAX_VALUE;
        for (int i = 0; i < bichos.size(); i++) {
            Bicho b = bichos.get(i);
            float d = (b.x - x) * (b.x - x) + (b.y - y) * (b.y - y);
            if (d < melhor) { melhor = d; perto = b; }
        }

        float limite = dp(72);
        if (perto != null && melhor < limite * limite) falar(perto);
        else falar(bichos.get(rnd.nextInt(bichos.size())));
    }

    private void falar(Bicho b) {
        String frase = b.falas[rnd.nextInt(b.falas.length)];
        if (b.falas.length > 1 && frase.equals(b.fala)) {
            frase = b.falas[rnd.nextInt(b.falas.length)];
        }
        b.fala = frase;
        b.layout = new StaticLayout(frase, texto, (int) dp(215),
                Layout.Alignment.ALIGN_NORMAL, 1.18f, 0f, false);
        b.larguraNome = textoNome.measureText(b.nome.toUpperCase(Locale.ROOT));
        b.alturaNome = dp(14);
        b.falaDur = Math.min(8f, 2.4f + frase.length() * 0.052f);
        b.falaAte = System.nanoTime() + (long) (b.falaDur * 1000000000f);
    }

    private float dp(float v) {
        return v * densidade;
    }
}
