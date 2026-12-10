package pt.hosalt.personagens;

import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.RectF;

/**
 * Desenho dos personagens em Canvas — a mesma linguagem visual da app de Windows
 * (contorno escuro, cores do elenco, olhos de contas).
 */
final class Desenho {

    static final int TINTA = Color.rgb(15, 23, 42);

    static final Paint contorno = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint corpo = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint detalhe = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint pele = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint claro = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint escuro = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint branco = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint sombra = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint linha = new Paint(Paint.ANTI_ALIAS_FLAG);
    static final Paint rosa = new Paint(Paint.ANTI_ALIAS_FLAG);

    static final Path caminho = new Path();
    static final RectF rect = new RectF();

    static {
        contorno.setStyle(Paint.Style.STROKE);
        contorno.setColor(TINTA);
        contorno.setStrokeCap(Paint.Cap.ROUND);
        contorno.setStrokeJoin(Paint.Join.ROUND);

        corpo.setStyle(Paint.Style.FILL);
        detalhe.setStyle(Paint.Style.FILL);

        pele.setStyle(Paint.Style.FILL);
        pele.setColor(Color.rgb(226, 232, 240));

        claro.setStyle(Paint.Style.FILL);
        escuro.setStyle(Paint.Style.FILL);
        branco.setStyle(Paint.Style.FILL);
        branco.setColor(Color.WHITE);

        rosa.setStyle(Paint.Style.FILL);
        rosa.setColor(Color.rgb(244, 114, 140));

        sombra.setStyle(Paint.Style.FILL);
        sombra.setColor(Color.argb(70, 0, 0, 0));

        linha.setStyle(Paint.Style.STROKE);
        linha.setStrokeCap(Paint.Cap.ROUND);
        linha.setStrokeJoin(Paint.Join.ROUND);
    }

    private Desenho() { }

    static void criatura(Canvas c, Bicho b, float s, float bob) {
        float cx = b.x;
        float cy = b.y + bob;

        contorno.setStrokeWidth(Math.max(1.6f, s * 0.026f));
        corpo.setColor(b.corCorpo);
        detalhe.setColor(b.corDetalhe);

        sombra(c, cx, cy, s);

        if (b.tipo == Bicho.HO_SALT) { hoSalt(c, cx, cy, s); return; }
        if (b.tipo == Bicho.COLHER) { colher(c, cx, cy, s); return; }
        gato(c, b, cx, cy, s);
    }

    static void sombra(Canvas c, float cx, float cy, float s) {
        rect.set(cx - s * 0.38f, cy + s * 0.36f, cx + s * 0.38f, cy + s * 0.52f);
        c.drawOval(rect, sombra);
    }

    // ---------------- gato ----------------
    private static void gato(Canvas c, Bicho b, float cx, float cy, float s) {
        float w = s, h = s;

        // cauda
        linha.setStrokeWidth(s * 0.085f);
        linha.setColor(b.corCorpo);
        rect.set(cx + w * 0.02f, cy - h * 0.04f, cx + w * 0.62f, cy + h * 0.44f);
        c.drawArc(rect, -75, 200, false, linha);

        // corpo
        if (b.tipo == Bicho.PAO) {
            rect.set(cx - w * 0.35f, cy + h * 0.01f, cx + w * 0.35f, cy + h * 0.42f);
            c.drawRoundRect(rect, s * 0.11f, s * 0.11f, corpo);
            c.drawRoundRect(rect, s * 0.11f, s * 0.11f, contorno);
        } else {
            rect.set(cx - w * 0.30f, cy + h * 0.02f, cx + w * 0.30f, cy + h * 0.42f);
            c.drawOval(rect, corpo);
            c.drawOval(rect, contorno);

            rect.set(cx - w * 0.26f, cy + h * 0.30f, cx - w * 0.06f, cy + h * 0.42f);
            c.drawOval(rect, corpo);
            rect.set(cx + w * 0.06f, cy + h * 0.30f, cx + w * 0.26f, cy + h * 0.42f);
            c.drawOval(rect, corpo);
        }

        // cabeça
        float hx = cx, hy = cy - h * 0.16f, hr = w * 0.265f;

        // orelhas
        float abertura = (b.tipo == Bicho.SPHYNX) ? 1.25f : 1f;
        orelha(c, hx - hr * 0.92f, hy - hr * 0.40f, hx - hr * 0.34f * abertura, hy - hr * 1.24f, hx - hr * 0.08f, hy - hr * 0.34f, corpo);
        orelha(c, hx + hr * 0.92f, hy - hr * 0.40f, hx + hr * 0.34f * abertura, hy - hr * 1.24f, hx + hr * 0.08f, hy - hr * 0.34f, corpo);

        rect.set(hx - hr, hy - hr, hx + hr, hy + hr);
        if (b.tipo == Bicho.METADE) {
            escuro.setColor(Color.rgb(24, 32, 44));
            c.drawOval(rect, escuro);
            int guardar = c.save();
            c.clipRect(hx, hy - hr - 2, hx + hr + 2, hy + hr + 4);
            claro.setColor(Color.rgb(240, 244, 248));
            c.drawOval(rect, claro);
            c.restoreToCount(guardar);
            c.drawOval(rect, contorno);
        } else {
            c.drawOval(rect, corpo);
            c.drawOval(rect, contorno);
        }

        // rugas do sphynx
        if (b.tipo == Bicho.SPHYNX) {
            linha.setStrokeWidth(Math.max(1f, s * 0.016f));
            linha.setColor(Color.rgb(214, 128, 160));
            rect.set(hx - hr * 0.45f, hy - hr * 0.55f, hx + hr * 0.45f, hy - hr * 0.05f);
            c.drawArc(rect, 200, 140, false, linha);
            rect.set(hx - hr * 0.35f, hy + hr * 0.30f, hx + hr * 0.35f, hy + hr * 0.70f);
            c.drawArc(rect, 200, 140, false, linha);
        }

        olhos(c, hx, hy + hr * 0.02f, hr, b.tipo == Bicho.SPHYNX);
        nariz(c, hx, hy + hr * 0.36f, hr);
        boca(c, hx, hy + hr * 0.52f, hr, b);

        // bigodes
        if (b.tipo != Bicho.SPHYNX) {
            linha.setStrokeWidth(Math.max(1f, s * 0.014f));
            linha.setColor(Color.argb(150, 71, 85, 105));
            c.drawLine(hx - hr * 0.45f, hy + hr * 0.42f, hx - hr * 1.10f, hy + hr * 0.30f, linha);
            c.drawLine(hx - hr * 0.45f, hy + hr * 0.58f, hx - hr * 1.10f, hy + hr * 0.62f, linha);
            c.drawLine(hx + hr * 0.45f, hy + hr * 0.42f, hx + hr * 1.10f, hy + hr * 0.30f, linha);
            c.drawLine(hx + hr * 0.45f, hy + hr * 0.58f, hx + hr * 1.10f, hy + hr * 0.62f, linha);
        }
    }

    // ---------------- Ho salt ----------------
    private static void hoSalt(Canvas c, float cx, float cy, float s) {
        float w = s, h = s;

        rect.set(cx - w * 0.25f, cy + h * 0.04f, cx + w * 0.25f, cy + h * 0.40f);
        c.drawRoundRect(rect, s * 0.10f, s * 0.10f, corpo);
        c.drawRoundRect(rect, s * 0.10f, s * 0.10f, contorno);

        // gola azul da camisola de pescador
        caminho.reset();
        caminho.moveTo(cx - w * 0.13f, cy + h * 0.04f);
        caminho.lineTo(cx + w * 0.13f, cy + h * 0.04f);
        caminho.lineTo(cx, cy + h * 0.16f);
        caminho.close();
        c.drawPath(caminho, detalhe);

        // pescoço
        rect.set(cx - w * 0.055f, cy - h * 0.13f, cx + w * 0.055f, cy + h * 0.07f);
        c.drawRect(rect, pele);

        // cabeça hexagonal de cristal de sal
        float hr = w * 0.27f;
        float hy = cy - h * 0.20f;
        caminho.reset();
        for (int i = 0; i < 6; i++) {
            double a = Math.PI / 180.0 * (60 * i - 90);
            float px = cx + (float) Math.cos(a) * hr;
            float py = hy + (float) Math.sin(a) * hr;
            if (i == 0) caminho.moveTo(px, py); else caminho.lineTo(px, py);
        }
        caminho.close();
        c.drawPath(caminho, branco);
        c.drawPath(caminho, contorno);

        // facetas
        linha.setStrokeWidth(Math.max(1f, s * 0.018f));
        linha.setColor(Color.rgb(203, 213, 225));
        c.drawLine(cx, hy - hr, cx, hy - hr * 0.45f, linha);
        c.drawLine(cx, hy - hr * 0.45f, cx + hr * 0.80f, hy - hr * 0.10f, linha);
        c.drawLine(cx, hy - hr * 0.45f, cx - hr * 0.80f, hy - hr * 0.10f, linha);

        olhos(c, cx, hy - hr * 0.05f, hr * 0.85f, false);

        linha.setStrokeWidth(Math.max(1.4f, s * 0.024f));
        linha.setColor(TINTA);
        rect.set(cx - hr * 0.22f, hy + hr * 0.28f, cx + hr * 0.22f, hy + hr * 0.54f);
        c.drawArc(rect, 20, 140, false, linha);
    }

    // ---------------- colher ----------------
    private static void colher(Canvas c, float cx, float cy, float s) {
        float w = s, h = s;

        rect.set(cx - w * 0.052f, cy + h * 0.02f, cx + w * 0.052f, cy + h * 0.44f);
        claro.setColor(Color.rgb(148, 163, 184));
        c.drawRoundRect(rect, w * 0.052f, w * 0.052f, claro);
        c.drawRoundRect(rect, w * 0.052f, w * 0.052f, contorno);

        rect.set(cx - w * 0.205f, cy - h * 0.36f, cx + w * 0.205f, cy + h * 0.10f);
        claro.setColor(Color.rgb(203, 213, 225));
        c.drawOval(rect, claro);
        c.drawOval(rect, contorno);

        rect.set(cx - w * 0.150f, cy - h * 0.31f, cx + w * 0.150f, cy + h * 0.05f);
        claro.setColor(Color.rgb(226, 232, 240));
        c.drawOval(rect, claro);

        // olhos de contas
        float r = w * 0.050f;
        escuro.setColor(TINTA);
        rect.set(cx - w * 0.105f - r, cy - h * 0.20f - r, cx - w * 0.105f + r, cy - h * 0.20f + r);
        c.drawOval(rect, escuro);
        rect.set(cx + w * 0.105f - r, cy - h * 0.20f - r, cx + w * 0.105f + r, cy - h * 0.20f + r);
        c.drawOval(rect, escuro);

        // boca neutra
        linha.setStrokeWidth(Math.max(1.4f, s * 0.022f));
        linha.setColor(TINTA);
        c.drawLine(cx - w * 0.085f, cy - h * 0.045f, cx + w * 0.085f, cy - h * 0.045f, linha);

        // brilho
        linha.setStrokeWidth(Math.max(1.5f, s * 0.03f));
        linha.setColor(Color.argb(220, 255, 255, 255));
        rect.set(cx - w * 0.135f, cy - h * 0.31f, cx + w * 0.09f, cy - h * 0.03f);
        c.drawArc(rect, 200, 70, false, linha);
    }

    // ---------------- olhos / nariz / boca ----------------
    static void olhos(Canvas c, float hx, float hy, float hr, boolean grande) {
        float r = hr * (grande ? 0.30f : 0.24f);
        float dx = hr * 0.40f;

        rect.set(hx - dx - r, hy - r * 1.1f, hx - dx + r, hy + r * 1.1f);
        c.drawOval(rect, branco);
        rect.set(hx + dx - r, hy - r * 1.1f, hx + dx + r, hy + r * 1.1f);
        c.drawOval(rect, branco);

        escuro.setColor(TINTA);
        rect.set(hx - dx - r * 0.42f, hy - r * 0.55f, hx - dx + r * 0.44f, hy + r * 0.70f);
        c.drawOval(rect, escuro);
        rect.set(hx + dx - r * 0.42f, hy - r * 0.55f, hx + dx + r * 0.44f, hy + r * 0.70f);
        c.drawOval(rect, escuro);
    }

    static void nariz(Canvas c, float hx, float hy, float hr) {
        caminho.reset();
        caminho.moveTo(hx - hr * 0.13f, hy);
        caminho.lineTo(hx + hr * 0.13f, hy);
        caminho.lineTo(hx, hy + hr * 0.13f);
        caminho.close();
        c.drawPath(caminho, rosa);
    }

    static void boca(Canvas c, float hx, float hy, float hr, Bicho b) {
        linha.setStrokeWidth(Math.max(1.3f, hr * 0.075f));
        linha.setColor(TINTA);
        rect.set(hx - hr * 0.24f, hy - hr * 0.10f, hx, hy + hr * 0.12f);
        c.drawArc(rect, 0, 150, false, linha);
        rect.set(hx, hy - hr * 0.10f, hx + hr * 0.24f, hy + hr * 0.12f);
        c.drawArc(rect, 30, 150, false, linha);
    }

    // ---------------- utilitários ----------------
    private static void orelha(Canvas c, float x1, float y1, float x2, float y2, float x3, float y3, Paint cor) {
        caminho.reset();
        caminho.moveTo(x1, y1);
        caminho.lineTo(x2, y2);
        caminho.lineTo(x3, y3);
        caminho.close();
        c.drawPath(caminho, cor);
        c.drawPath(caminho, contorno);
    }
}
