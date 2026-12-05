using Android.Views;
using Android.Widget;
using Android.Graphics;
using Android.Graphics.Drawables;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Telas;

public abstract class TelaBase : Activity
{
    protected LinearLayout Conteudo = null!;
    protected TextView Status = null!;
    protected bool Ocupado;
    protected enum EstiloBotao { Secundario, Principal, Destrutivo }

    private static readonly Color FundoPagina = Color.Rgb(11, 16, 32);
    private static readonly Color FundoCartao = Color.Rgb(22, 29, 48);
    private static readonly Color FundoElevado = Color.Rgb(31, 41, 67);
    private static readonly Color Borda = Color.Rgb(56, 69, 104);
    private static readonly Color Tinta = Color.Rgb(237, 240, 255);
    private static readonly Color TextoSecundario = Color.Rgb(174, 185, 214);
    private static readonly Color Destaque = Color.Rgb(124, 92, 255);
    private static readonly Color Verde = Color.Rgb(67, 213, 159);
    protected int Dp(int valor) => (int)(valor * Resources!.DisplayMetrics!.Density + 0.5f);

    protected GradientDrawable Fundo(Color cor, Color borda)
    {
        var fundo = new GradientDrawable();
        fundo.SetColor(cor);
        fundo.SetCornerRadius(Dp(12));
        fundo.SetStroke(Dp(1), borda);
        return fundo;
    }

    private LinearLayout.LayoutParams Espaco(int topo, int fundo) =>
        new(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        { TopMargin = Dp(topo), BottomMargin = Dp(fundo) };

    protected void Montar(string titulo, string descricao, Action? voltar = null)
    {
#if !DEBUG
        Window?.SetFlags(WindowManagerFlags.Secure, WindowManagerFlags.Secure);
#endif
        var scroll = new ScrollView(this) { FillViewport = true };
        Conteudo = new LinearLayout(this) { Orientation = Orientation.Vertical };
        Conteudo.SetPadding(Dp(20), Dp(40), Dp(20), Dp(32));
        Conteudo.SetBackgroundColor(FundoPagina);
        scroll.AddView(Conteudo);
        SetContentView(scroll);
        var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        header.SetGravity(GravityFlags.CenterVertical);
        header.AddView(Marca(), new LinearLayout.LayoutParams(Dp(40), Dp(40)) { RightMargin = Dp(10) });
        var heading = new TextView(this) { Text = titulo, TextSize = 27 };
        heading.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        heading.SetTextColor(Color.White);
        header.AddView(heading, new LinearLayout.LayoutParams(0, Dp(58), 1));
        if (voltar is not null)
        {
            var voltarButton = new Button(this)
            {
                Text = "‹",
                TextSize = 30,
                ContentDescription = "Voltar"
            };
            voltarButton.SetAllCaps(false);
            voltarButton.SetTextColor(Color.White);
            voltarButton.Background = Fundo(FundoElevado, Borda);
            voltarButton.Click += (_, _) => voltar();
            header.AddView(voltarButton, new LinearLayout.LayoutParams(Dp(56), Dp(56)));
        }
        Conteudo.AddView(header, Espaco(0, 0));
        Texto(descricao).SetTextColor(TextoSecundario);
        Status = Texto("");
        Status.AccessibilityLiveRegion = AccessibilityLiveRegion.Polite;
        Status.SetPadding(Dp(12), Dp(8), Dp(12), Dp(8));
        Status.SetTextColor(TextoSecundario);
        Status.Background = Fundo(FundoCartao, Borda);
    }

    protected void MontarDashboard(string titulo, string descricao, Action? menu = null)
    {
#if !DEBUG
        Window?.SetFlags(WindowManagerFlags.Secure, WindowManagerFlags.Secure);
#endif
        var scroll = new ScrollView(this) { FillViewport = true };
        Conteudo = new LinearLayout(this) { Orientation = Orientation.Vertical };
        Conteudo.SetPadding(Dp(20), Dp(38), Dp(20), Dp(28));
        Conteudo.SetBackgroundColor(FundoPagina);
        scroll.AddView(Conteudo);
        SetContentView(scroll);

        var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        header.SetGravity(GravityFlags.CenterVertical);
        header.AddView(Marca(), new LinearLayout.LayoutParams(Dp(40), Dp(40)) { RightMargin = Dp(10) });
        var heading = new TextView(this) { Text = titulo, TextSize = 27 };
        heading.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        heading.SetTextColor(Color.White);
        header.AddView(heading, new LinearLayout.LayoutParams(0, Dp(56), 1));
        if (menu is not null)
        {
            var menuButton = new Button(this) { Text = "☰", TextSize = 22, ContentDescription = "Abrir menu" };
            menuButton.SetAllCaps(false);
            menuButton.SetTextColor(Color.White);
            menuButton.Background = Fundo(FundoElevado, Borda);
            menuButton.Click += (_, _) => menu();
            header.AddView(menuButton, new LinearLayout.LayoutParams(Dp(56), Dp(56)));
        }
        Conteudo.AddView(header, Espaco(0, 0));
        var subtitle = TextoDashboard(descricao, 14, TextoSecundario);
        subtitle.SetPadding(0, 0, 0, Dp(16));
        Conteudo.AddView(subtitle, Espaco(0, 0));
        Status = TextoDashboard("", 13, TextoSecundario);
        Status.AccessibilityLiveRegion = AccessibilityLiveRegion.Polite;
        Status.Background = Fundo(FundoCartao, Borda);
        Status.SetPadding(Dp(12), Dp(8), Dp(12), Dp(8));
        Conteudo.AddView(Status, Espaco(0, 12));
    }

    protected LinearLayout CartaoDashboard(string titulo, string? detalhe = null, Color? destaque = null)
    {
        var card = new LinearLayout(this) { Orientation = Orientation.Vertical };
        card.SetPadding(Dp(16), Dp(14), Dp(16), Dp(14));
        card.Background = Fundo(FundoCartao, Borda);
        var title = TextoDashboard(titulo.ToUpperInvariant(), 12, destaque ?? Destaque);
        title.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        card.AddView(title);
        if (!string.IsNullOrWhiteSpace(detalhe))
            card.AddView(TextoDashboard(detalhe, 13, TextoSecundario));
        Conteudo.AddView(card, Espaco(0, 10));
        return card;
    }

    protected TextView TextoDashboard(string texto, float tamanho, Color cor)
    {
        var view = new TextView(this) { Text = texto, TextSize = tamanho };
        view.SetTextColor(cor);
        view.SetPadding(0, Dp(3), 0, Dp(3));
        return view;
    }

    protected void ValorDashboard(LinearLayout card, string valor, Color cor = default)
    {
        if (cor == default)
            cor = Color.White;
        var view = TextoDashboard(valor, 25, cor);
        view.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        card.AddView(view);
    }

    protected TextView Texto(string text)
    {
        var view = new TextView(this) { Text = text, TextSize = 16 };
        view.SetTextColor(Tinta);
        view.SetPadding(0, Dp(6), 0, Dp(6));
        Conteudo.AddView(view, Espaco(0, 4));
        return view;
    }

    protected void Secao(string titulo, string? descricao = null)
    {
        var heading = Texto(titulo);
        heading.TextSize = 20;
        heading.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        heading.LayoutParameters = Espaco(20, 4);
        if (descricao is not null) Texto(descricao).SetTextColor(TextoSecundario);
    }

    protected EditText Campo(string dica, bool senha = false)
    {
        var label = Texto(dica);
        label.TextSize = 14;
        label.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        var field = new EditText(this)
        {
            Id = View.GenerateViewId(), Hint = dica, TextSize = 16,
            InputType = senha ? global::Android.Text.InputTypes.ClassText | global::Android.Text.InputTypes.TextVariationPassword : global::Android.Text.InputTypes.ClassText
        };
        label.LabelFor = field.Id;
        field.SetTextColor(Tinta);
        field.SetHintTextColor(TextoSecundario);
        field.SetMinHeight(Dp(52));
        field.SetPadding(Dp(14), Dp(12), Dp(14), Dp(12));
        field.Background = Fundo(FundoElevado, Borda);
        field.SaveEnabled = false;
        Conteudo.AddView(field, Espaco(0, 12));
        return field;
    }

    protected EditText CampoEmail()
    {
        var campo = Campo("Email");
        campo.InputType = global::Android.Text.InputTypes.ClassText | global::Android.Text.InputTypes.TextVariationEmailAddress;
        return campo;
    }

    protected bool Obrigatorio(EditText campo, string mensagem)
    {
        campo.Error = null;
        if (!string.IsNullOrWhiteSpace(campo.Text)) return true;
        campo.Error = mensagem;
        campo.RequestFocus();
        Status.Text = mensagem;
        return false;
    }

    protected Spinner Selecao(string titulo, string[] rotulos, int selecionado)
    {
        var label = Texto(titulo);
        var spinner = new Spinner(this) { Id = View.GenerateViewId(), SaveEnabled = false };
        label.LabelFor = spinner.Id;
        var adapter = new ArrayAdapter<string>(this, global::Android.Resource.Layout.SimpleSpinnerItem, rotulos);
        adapter.SetDropDownViewResource(global::Android.Resource.Layout.SimpleSpinnerDropDownItem);
        spinner.Adapter = adapter;
        spinner.SetMinimumHeight(Dp(52));
        spinner.Background = Fundo(FundoElevado, Borda);
        spinner.SetSelection(selecionado);
        Conteudo.AddView(spinner, Espaco(0, 12));
        return spinner;
    }

    protected Button Botao(string text, Func<Task> action, EstiloBotao estilo = EstiloBotao.Secundario)
    {
        var principal = estilo == EstiloBotao.Principal;
        var cor = estilo == EstiloBotao.Destrutivo ? Color.Rgb(222, 78, 101) : Destaque;
        var button = new Button(this) { Text = text, TextSize = 16 };
        button.SetAllCaps(false);
        button.SetMinHeight(Dp(52));
        button.SetPadding(Dp(16), Dp(12), Dp(16), Dp(12));
        button.SetTextColor(principal ? Color.White : Tinta);
        var estados = new StateListDrawable();
        estados.AddState(new[] { -global::Android.Resource.Attribute.StateEnabled }, Fundo(FundoCartao, Borda));
        estados.AddState(new[] { global::Android.Resource.Attribute.StatePressed }, Fundo(principal ? Color.Rgb(93, 70, 210) : FundoElevado, cor));
        estados.AddState(Array.Empty<int>(), Fundo(principal ? Destaque : FundoCartao, principal ? Destaque : Borda));
        button.Background = new RippleDrawable(
            global::Android.Content.Res.ColorStateList.ValueOf(Color.Argb(96, 255, 255, 255)), estados, null);
        Conteudo.AddView(button, Espaco(4, 8));
        button.Click += async (_, _) =>
        {
            if (Ocupado) return;
            button.PerformHapticFeedback(FeedbackConstants.KeyboardTap);
            Ocupado = true; button.Enabled = false; Status.Text = "Aguarde...";
            try { await action(); }
            catch (Exception ex) { Status.Text = Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para(ex); }
            finally { Ocupado = false; button.Enabled = true; }
        };
        return button;
    }

    protected void Abrir<T>() where T : Activity { StartActivity(new global::Android.Content.Intent().SetClassName("br.com.finance.assistente", "br.com.finance.assistente." + typeof(T).Name)); }
    protected void Acesso()
    {
        var intent = new global::Android.Content.Intent().SetClassName("br.com.finance.assistente", "br.com.finance.assistente.AcessoActivity");
        intent.SetFlags(global::Android.Content.ActivityFlags.NewTask | global::Android.Content.ActivityFlags.ClearTask);
        StartActivity(intent); Finish();
    }

    private TextView Marca()
    {
        var marca = new TextView(this) { Text = "W", TextSize = 18, Gravity = GravityFlags.Center };
        marca.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        marca.SetTextColor(Color.White);
        marca.Background = Fundo(Verde, Verde);
        return marca;
    }

}
