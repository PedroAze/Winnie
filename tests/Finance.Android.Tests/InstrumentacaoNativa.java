package br.com.finance.assistente.tests;

// Ponte nativa: inicializa o app alvo sem exigir callbacks Mono no APK de testes.
public final class InstrumentacaoNativa extends android.app.Instrumentation {
    private android.os.Bundle argumentos;
    @Override public void onCreate(android.os.Bundle args) { argumentos = args; super.onCreate(args); start(); }
    private android.widget.Button botao(android.view.View root, String texto) {
        if (root instanceof android.widget.Button && texto.equals(((android.widget.Button)root).getText().toString())) return (android.widget.Button)root;
        if (root instanceof android.view.ViewGroup) {
            android.view.ViewGroup grupo = (android.view.ViewGroup)root;
            for (int i=0;i<grupo.getChildCount();i++) { android.widget.Button b=botao(grupo.getChildAt(i),texto); if(b!=null)return b; }
        }
        return null;
    }
    private String mensagens(android.view.View view) {
        if (view instanceof android.widget.EditText || view instanceof android.widget.Button) return "";
        if (view instanceof android.widget.TextView) return ((android.widget.TextView)view).getText().toString()+" | ";
        String out="";
        if(view instanceof android.view.ViewGroup) { android.view.ViewGroup g=(android.view.ViewGroup)view; for(int i=0;i<g.getChildCount();i++) out+=mensagens(g.getChildAt(i)); }
        return out;
    }
    private android.widget.EditText campo(android.view.View root, String hint) {
        if (root instanceof android.widget.EditText && hint.equals(String.valueOf(((android.widget.EditText)root).getHint()))) return (android.widget.EditText)root;
        if (root instanceof android.view.ViewGroup) {
            android.view.ViewGroup grupo = (android.view.ViewGroup)root;
            for (int i=0;i<grupo.getChildCount();i++) { android.widget.EditText e=campo(grupo.getChildAt(i),hint); if(e!=null)return e; }
        }
        return null;
    }
    private void verificarNavegacao(android.app.Activity entrada, String botaoEntrada,
                                   String destino, String campoEsperado) {
        android.app.Instrumentation.ActivityMonitor monitor = addMonitor(destino, null, false);
        runOnMainSync(() -> botao(entrada.getWindow().getDecorView(), botaoEntrada).performClick());
        android.app.Activity aberta = monitor.waitForActivityWithTimeout(10000);
        removeMonitor(monitor);
        if (aberta == null) throw new IllegalStateException("Navegacao ausente: " + destino);
        waitForIdleSync();
        try {
            if (campo(aberta.getWindow().getDecorView(), campoEsperado) == null)
                throw new IllegalStateException("Formulario ausente: " + destino);
            if (botao(aberta.getWindow().getDecorView(), "Voltar para entrar") == null)
                throw new IllegalStateException("Retorno ausente");
            runOnMainSync(() -> botao(aberta.getWindow().getDecorView(), "Voltar para entrar").performClick());
            waitForIdleSync();
        } finally { runOnMainSync(() -> aberta.finish()); }
    }
    @Override public void onStart() {
        android.os.Bundle result = new android.os.Bundle();
        android.app.Activity activity = null;
        int status = android.app.Activity.RESULT_CANCELED;
        try {
            android.content.Intent intent = getTargetContext().getPackageManager()
                .getLaunchIntentForPackage("br.com.finance.assistente");
            if (intent == null) throw new IllegalStateException("Sem tela inicial");
            intent.addFlags(android.content.Intent.FLAG_ACTIVITY_NEW_TASK);
            activity = startActivitySync(intent);
            waitForIdleSync();
            if (activity == null || activity.isFinishing()) throw new IllegalStateException("Tela encerrada");
            final android.app.Activity tela = activity;
            if (botao(tela.getWindow().getDecorView(), "Entrar") == null) throw new IllegalStateException("Tela de acesso ausente");
            if (campo(tela.getWindow().getDecorView(), "Codigo de recuperacao recebido por email") != null)
                throw new IllegalStateException("Recuperacao misturada ao login");
            verificarNavegacao(tela, "Criar cadastro", "br.com.finance.assistente.SignUpActivity", "Email");
            verificarNavegacao(tela, "Esqueci minha senha", "br.com.finance.assistente.PasswordRecoveryActivity", "Codigo de recuperacao recebido por email");
            if (argumentos != null && "true".equals(argumentos.getString("somenteUi"))) {
                result.putString("stream", "PASS: entrada, cadastro, recuperacao e retorno sem enviar credenciais.\n");
                status = android.app.Activity.RESULT_OK;
                return;
            }
            javax.net.ssl.HttpsURLConnection conn = (javax.net.ssl.HttpsURLConnection)new java.net.URL("https://localhost:5081/api/assistente/perfil").openConnection();
            conn.setConnectTimeout(10000); conn.setReadTimeout(10000);
            if(conn.getResponseCode()!=401) throw new IllegalStateException("Contrato anonimo invalido");
            conn.disconnect();
            if(argumentos != null && argumentos.containsKey("email")) {
                android.app.Instrumentation.ActivityMonitor monitor = addMonitor(argumentos.getString("perfilActivity"), null, false);
                runOnMainSync(() -> {
                    campo(tela.getWindow().getDecorView(), "Email").setText(argumentos.getString("email"));
                    campo(tela.getWindow().getDecorView(), "Senha").setText(argumentos.getString("senha"));
                    botao(tela.getWindow().getDecorView(), "Entrar").performClick();
                });
                android.app.Activity perfil=monitor.waitForActivityWithTimeout(20000);
                removeMonitor(monitor);
                if(perfil==null) throw new IllegalStateException("Login nao abriu perfil: " + mensagens(tela.getWindow().getDecorView()));
                waitForIdleSync();
                if(botao(perfil.getWindow().getDecorView(), "Configurar captura")==null) throw new IllegalStateException("Perfil sem captura");
                runOnMainSync(() -> botao(perfil.getWindow().getDecorView(), "Sair").performClick());
            }
            result.putString("stream", "PASS: tela de acesso, HTTPS com certificado validado e login/perfil quando solicitado.\n");
            status = android.app.Activity.RESULT_OK;
        } catch (Exception ex) {
            result.putString("stream", "FAIL: " + ex.getClass().getSimpleName() + (ex instanceof IllegalStateException ? " - " + ex.getMessage() : "") + "\n");
        } finally {
            if (activity != null) { final android.app.Activity opened = activity; runOnMainSync(() -> opened.finish()); }
            finish(status, result);
        }
    }
}
