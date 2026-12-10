package pt.hosalt.personagens;

import android.app.Activity;
import android.content.Intent;
import android.graphics.Color;
import android.net.Uri;
import android.os.Bundle;
import android.view.Window;

/**
 * Ecrã único da app: os personagens do Ho salt a seguir o dedo.
 * Equivalente Android do hosaltpersonagens_rato.exe (Windows).
 */
public class MainActivity extends Activity {

    private Palco palco;

    @Override
    protected void onCreate(Bundle estado) {
        super.onCreate(estado);
        palco = new Palco(this);
        setContentView(palco);
        palco.setKeepScreenOn(true);
        Window w = getWindow();
        w.setStatusBarColor(Color.rgb(9, 16, 28));
        w.setNavigationBarColor(Color.rgb(9, 16, 28));
    }

    @Override
    protected void onResume() {
        super.onResume();
        palco.retomar();
    }

    @Override
    protected void onPause() {
        palco.parar();
        super.onPause();
    }

    /** Duplo toque num personagem: abre o canal do YouTube. */
    void abrirCanal() {
        try {
            startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse("https://www.youtube.com/@ho_salt")));
        } catch (Exception e) {
            // sem navegador instalado: ignora
        }
    }
}
