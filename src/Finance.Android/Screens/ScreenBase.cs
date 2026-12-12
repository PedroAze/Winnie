using Android.Views;
using Android.Widget;
using Android.Graphics;
using Android.Graphics.Drawables;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

public abstract class ScreenBase : Activity
{
    protected LinearLayout ContentLayout = null!;
    protected TextView Status = null!;
    protected bool Busy;
    protected enum ButtonStyle { Secondary, Primary, Destructive }

    private static readonly Color PageBackground = Color.Rgb(11, 16, 32);
    private static readonly Color CardBackground = Color.Rgb(22, 29, 48);
    private static readonly Color ElevatedBackground = Color.Rgb(31, 41, 67);
    private static readonly Color Border = Color.Rgb(56, 69, 104);
    private static readonly Color Ink = Color.Rgb(237, 240, 255);
    private static readonly Color SecondaryText = Color.Rgb(174, 185, 214);
    private static readonly Color Accent = Color.Rgb(124, 92, 255);
    private static readonly Color Green = Color.Rgb(67, 213, 159);
    protected int Dp(int amount) => (int)(amount * Resources!.DisplayMetrics!.Density + 0.5f);

    protected GradientDrawable Background(Color color, Color border)
    {
        var background = new GradientDrawable();
        background.SetColor(color);
        background.SetCornerRadius(Dp(12));
        background.SetStroke(Dp(1), border);
        return background;
    }

    private LinearLayout.LayoutParams Spacing(int top, int background) =>
        new(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        { TopMargin = Dp(top), BottomMargin = Dp(background) };

    protected void SetUpScreen(string title, string description, Action? back = null)
    {
#if !DEBUG
        Window?.SetFlags(WindowManagerFlags.Secure, WindowManagerFlags.Secure);
#endif
        var scroll = new ScrollView(this) { FillViewport = true };
        ContentLayout = new LinearLayout(this) { Orientation = Orientation.Vertical };
        ContentLayout.SetPadding(Dp(20), Dp(40), Dp(20), Dp(32));
        ContentLayout.SetBackgroundColor(PageBackground);
        scroll.AddView(ContentLayout);
        SetContentView(scroll);
        var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        header.SetGravity(GravityFlags.CenterVertical);
        header.AddView(Brand(), new LinearLayout.LayoutParams(Dp(40), Dp(40)) { RightMargin = Dp(10) });
        var heading = new TextView(this) { Text = title, TextSize = 27 };
        heading.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        heading.SetTextColor(Color.White);
        header.AddView(heading, new LinearLayout.LayoutParams(0, Dp(58), 1));
        if (back is not null)
        {
            var backButton = new Button(this)
            {
                Text = "‹",
                TextSize = 30,
                ContentDescription = "Voltar"
            };
            backButton.SetAllCaps(false);
            backButton.SetTextColor(Color.White);
            backButton.Background = Background(ElevatedBackground, Border);
            backButton.Click += (_, _) => back();
            header.AddView(backButton, new LinearLayout.LayoutParams(Dp(56), Dp(56)));
        }
        ContentLayout.AddView(header, Spacing(0, 0));
        AddText(description).SetTextColor(SecondaryText);
        Status = AddText("");
        Status.AccessibilityLiveRegion = AccessibilityLiveRegion.Polite;
        Status.SetPadding(Dp(12), Dp(8), Dp(12), Dp(8));
        Status.SetTextColor(SecondaryText);
        Status.Background = Background(CardBackground, Border);
    }

    protected void SetUpDashboard(string title, string description, Action? menu = null)
    {
#if !DEBUG
        Window?.SetFlags(WindowManagerFlags.Secure, WindowManagerFlags.Secure);
#endif
        var scroll = new ScrollView(this) { FillViewport = true };
        ContentLayout = new LinearLayout(this) { Orientation = Orientation.Vertical };
        ContentLayout.SetPadding(Dp(20), Dp(38), Dp(20), Dp(28));
        ContentLayout.SetBackgroundColor(PageBackground);
        scroll.AddView(ContentLayout);
        SetContentView(scroll);

        var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        header.SetGravity(GravityFlags.CenterVertical);
        header.AddView(Brand(), new LinearLayout.LayoutParams(Dp(40), Dp(40)) { RightMargin = Dp(10) });
        var heading = new TextView(this) { Text = title, TextSize = 27 };
        heading.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        heading.SetTextColor(Color.White);
        header.AddView(heading, new LinearLayout.LayoutParams(0, Dp(56), 1));
        if (menu is not null)
        {
            var menuButton = new Button(this) { Text = "☰", TextSize = 22, ContentDescription = "Abrir menu" };
            menuButton.SetAllCaps(false);
            menuButton.SetTextColor(Color.White);
            menuButton.Background = Background(ElevatedBackground, Border);
            menuButton.Click += (_, _) => menu();
            header.AddView(menuButton, new LinearLayout.LayoutParams(Dp(56), Dp(56)));
        }
        ContentLayout.AddView(header, Spacing(0, 0));
        var subtitle = DashboardText(description, 14, SecondaryText);
        subtitle.SetPadding(0, 0, 0, Dp(16));
        ContentLayout.AddView(subtitle, Spacing(0, 0));
        Status = DashboardText("", 13, SecondaryText);
        Status.AccessibilityLiveRegion = AccessibilityLiveRegion.Polite;
        Status.Background = Background(CardBackground, Border);
        Status.SetPadding(Dp(12), Dp(8), Dp(12), Dp(8));
        ContentLayout.AddView(Status, Spacing(0, 12));
    }

    protected LinearLayout DashboardCard(string title, string? detail = null, Color? accent = null)
    {
        var card = new LinearLayout(this) { Orientation = Orientation.Vertical };
        card.SetPadding(Dp(16), Dp(14), Dp(16), Dp(14));
        card.Background = Background(CardBackground, Border);
        var heading = DashboardText(title.ToUpperInvariant(), 12, accent ?? Accent);
        heading.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        card.AddView(heading);
        if (!string.IsNullOrWhiteSpace(detail))
            card.AddView(DashboardText(detail, 13, SecondaryText));
        ContentLayout.AddView(card, Spacing(0, 10));
        return card;
    }

    protected TextView DashboardText(string text, float size, Color color)
    {
        var view = new TextView(this) { Text = text, TextSize = size };
        view.SetTextColor(color);
        view.SetPadding(0, Dp(3), 0, Dp(3));
        return view;
    }

    protected void DashboardValue(LinearLayout card, string amount, Color color = default)
    {
        if (color == default)
            color = Color.White;
        var view = DashboardText(amount, 25, color);
        view.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        card.AddView(view);
    }

    protected TextView AddText(string text)
    {
        var view = new TextView(this) { Text = text, TextSize = 16 };
        view.SetTextColor(Ink);
        view.SetPadding(0, Dp(6), 0, Dp(6));
        ContentLayout.AddView(view, Spacing(0, 4));
        return view;
    }

    protected void AddSection(string title, string? description = null)
    {
        var heading = AddText(title);
        heading.TextSize = 20;
        heading.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        heading.LayoutParameters = Spacing(20, 4);
        if (description is not null) AddText(description).SetTextColor(SecondaryText);
    }

    protected EditText AddField(string hint, bool password = false)
    {
        var label = AddText(hint);
        label.TextSize = 14;
        label.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        var field = new EditText(this)
        {
            Id = View.GenerateViewId(), Hint = hint, TextSize = 16,
            InputType = password ? global::Android.Text.InputTypes.ClassText | global::Android.Text.InputTypes.TextVariationPassword : global::Android.Text.InputTypes.ClassText
        };
        label.LabelFor = field.Id;
        field.SetTextColor(Ink);
        field.SetHintTextColor(SecondaryText);
        field.SetMinHeight(Dp(52));
        field.SetPadding(Dp(14), Dp(12), Dp(14), Dp(12));
        field.Background = Background(ElevatedBackground, Border);
        field.SaveEnabled = false;
        ContentLayout.AddView(field, Spacing(0, 12));
        return field;
    }

    protected EditText AddEmailField()
    {
        var field = AddField("Email");
        field.InputType = global::Android.Text.InputTypes.ClassText | global::Android.Text.InputTypes.TextVariationEmailAddress;
        return field;
    }

    protected bool Required(EditText field, string message)
    {
        field.Error = null;
        if (!string.IsNullOrWhiteSpace(field.Text)) return true;
        field.Error = message;
        field.RequestFocus();
        Status.Text = message;
        return false;
    }

    protected Spinner AddSelect(string title, string[] labels, int selected)
    {
        var label = AddText(title);
        var spinner = new Spinner(this) { Id = View.GenerateViewId(), SaveEnabled = false };
        label.LabelFor = spinner.Id;
        var adapter = new ArrayAdapter<string>(this, global::Android.Resource.Layout.SimpleSpinnerItem, labels);
        adapter.SetDropDownViewResource(global::Android.Resource.Layout.SimpleSpinnerDropDownItem);
        spinner.Adapter = adapter;
        spinner.SetMinimumHeight(Dp(52));
        spinner.Background = Background(ElevatedBackground, Border);
        spinner.SetSelection(selected);
        ContentLayout.AddView(spinner, Spacing(0, 12));
        return spinner;
    }

    protected Button AddButton(string text, Func<Task> action, ButtonStyle style = ButtonStyle.Secondary)
    {
        var primary = style == ButtonStyle.Primary;
        var color = style == ButtonStyle.Destructive ? Color.Rgb(222, 78, 101) : Accent;
        var button = new Button(this) { Text = text, TextSize = 16 };
        button.SetAllCaps(false);
        button.SetMinHeight(Dp(52));
        button.SetPadding(Dp(16), Dp(12), Dp(16), Dp(12));
        button.SetTextColor(primary ? Color.White : Ink);
        var states = new StateListDrawable();
        states.AddState(new[] { -global::Android.Resource.Attribute.StateEnabled }, Background(CardBackground, Border));
        states.AddState(new[] { global::Android.Resource.Attribute.StatePressed }, Background(primary ? Color.Rgb(93, 70, 210) : ElevatedBackground, color));
        states.AddState(Array.Empty<int>(), Background(primary ? Accent : CardBackground, primary ? Accent : Border));
        button.Background = new RippleDrawable(
            global::Android.Content.Res.ColorStateList.ValueOf(Color.Argb(96, 255, 255, 255)), states, null);
        ContentLayout.AddView(button, Spacing(4, 8));
        button.Click += async (_, _) =>
        {
            if (Busy) return;
            button.PerformHapticFeedback(FeedbackConstants.KeyboardTap);
            Busy = true; button.Enabled = false; Status.Text = "Aguarde...";
            try { await action(); }
            catch (Exception ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
            finally { Busy = false; button.Enabled = true; }
        };
        return button;
    }

    protected void Open<T>() where T : Activity { StartActivity(new global::Android.Content.Intent().SetClassName("br.com.finance.assistente", "br.com.finance.assistente." + typeof(T).Name)); }
    protected void OpenLogin()
    {
        var intent = new global::Android.Content.Intent().SetClassName("br.com.finance.assistente", "br.com.finance.assistente.LoginActivity");
        intent.SetFlags(global::Android.Content.ActivityFlags.NewTask | global::Android.Content.ActivityFlags.ClearTask);
        StartActivity(intent); Finish();
    }

    private TextView Brand()
    {
        var brand = new TextView(this) { Text = "W", TextSize = 18, Gravity = GravityFlags.Center };
        brand.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        brand.SetTextColor(Color.White);
        brand.Background = Background(Green, Green);
        return brand;
    }

}
