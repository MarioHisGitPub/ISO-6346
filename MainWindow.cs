using System;
using Gtk;
using Gdk;

namespace ContainerValidatorApp
{
    public class MainWindow : Gtk.Window
    {
        private TextView consoleView = null!;
        private Entry inputEntry = null!;
        private Button checkButton = null!;

        public MainWindow() : base("Container Validator")
        {
            SetDefaultSize(700, 500);
            DeleteEvent += delegate { Application.Quit(); };

            LoadCSS();
            BuildUI();
            ShowAll();

            // Initial message
            WriteLine("Welcome! Enter a container number to validate.");
            WriteLine("Examples: CSQU3054383, TEMU1234567");
            WriteLine("");
        }

        private void LoadCSS()
        {
            CssProvider css = new CssProvider();
            
            string cssFile = "style.css";
            string fullPath = System.IO.Path.GetFullPath(cssFile);
            
            if (System.IO.File.Exists(cssFile))
            {
                try
                {
                    css.LoadFromPath(cssFile);
                    Console.WriteLine($"CSS loaded successfully from: {fullPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading CSS: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Warning: {cssFile} not found at {fullPath}");
                Console.WriteLine("Using default GTK theme.");
            }
            
            StyleContext.AddProviderForScreen(Gdk.Screen.Default, css, 800);
        }

        private void BuildUI()
        {
            // Main vertical layout with padding
            Box mainVbox = new Box(Orientation.Vertical, 0);
            mainVbox.BorderWidth = 20;

            // Header with title and logo
            Box headerBox = new Box(Orientation.Horizontal, 10);

            // Title section (left side)
            Box titleBox = new Box(Orientation.Vertical, 5);
            
            Label titleLabel = new Label("Container Number Validator");
            titleLabel.StyleContext.AddClass("title-label");
            titleLabel.Halign = Align.Start;
            titleBox.PackStart(titleLabel, false, false, 0);

            Label subtitleLabel = new Label("Enter container numbers to validate (Format: 4 letters + 6 digits + check digit)");
            subtitleLabel.StyleContext.AddClass("subtitle-label");
            subtitleLabel.Halign = Align.Start;
            titleBox.PackStart(subtitleLabel, false, false, 0);

            // Logo (right side)
            Box logoBox = new Box(Orientation.Vertical, 0);
            logoBox.Halign = Align.End;
            logoBox.Valign = Align.Start;
            
            LoadLogo(logoBox);

            headerBox.PackStart(titleBox, true, true, 0);
            headerBox.PackStart(logoBox, false, false, 0);
            
            mainVbox.PackStart(headerBox, false, false, 10);

            // Console output area with blue border
            EventBox consoleBox = new EventBox();
            consoleBox.StyleContext.AddClass("console-box");
            
            Frame consoleFrame = new Frame();
            consoleFrame.ShadowType = ShadowType.In;
            
            consoleView = new TextView();
            consoleView.Editable = false;
            consoleView.CursorVisible = false;
            consoleView.WrapMode = WrapMode.Word;
            consoleView.StyleContext.AddClass("console-view");
            consoleView.LeftMargin = 10;
            consoleView.RightMargin = 10;
            
            ScrolledWindow scrolled = new ScrolledWindow();
            scrolled.ShadowType = ShadowType.None;
            scrolled.Add(consoleView);
            consoleFrame.Add(scrolled);
            consoleBox.Add(consoleFrame);

            mainVbox.PackStart(consoleBox, true, true, 15);

            // Input section
            Label inputLabel = new Label("Container Number:");
            inputLabel.StyleContext.AddClass("input-label");
            inputLabel.Halign = Align.Start;
            mainVbox.PackStart(inputLabel, false, false, 5);

            // Entry and Button container
            Box inputBox = new Box(Orientation.Horizontal, 10);

            // Styled entry with frame
            Frame entryFrame = new Frame();
            entryFrame.ShadowType = ShadowType.In;
            
            inputEntry = new Entry();
            inputEntry.StyleContext.AddClass("input-entry");
            inputEntry.Activated += OnCheckButtonClicked;
            inputEntry.MarginTop = 8;
            inputEntry.MarginBottom = 8;
            inputEntry.MarginStart = 12;
            inputEntry.MarginEnd = 12;
            
            entryFrame.Add(inputEntry);

            // Styled button - white background with blue text
            checkButton = new Button();
            checkButton.Label = "Validate";
            checkButton.SetSizeRequest(120, 45);
            checkButton.StyleContext.AddClass("validate-button");
            checkButton.Clicked += OnCheckButtonClicked;

            // Button frame for shadow effect
            Frame buttonFrame = new Frame();
            buttonFrame.ShadowType = ShadowType.Out;
            buttonFrame.Add(checkButton);

            inputBox.PackStart(entryFrame, true, true, 0);
            inputBox.PackStart(buttonFrame, false, false, 0);

            mainVbox.PackStart(inputBox, false, false, 0);

            Add(mainVbox);
        }

        private void LoadLogo(Box logoBox)
        {
            string logoFile = "logo.png";
            if (System.IO.File.Exists(logoFile))
            {
                try
                {
                    // Load and scale the image properly
                    Pixbuf originalPixbuf = new Pixbuf(logoFile);
                    Pixbuf scaledPixbuf = originalPixbuf.ScaleSimple(60, 60, InterpType.Bilinear);
                    Gtk.Image logoImage = new Gtk.Image(scaledPixbuf);
                    logoImage.StyleContext.AddClass("logo-image");
                    logoBox.PackStart(logoImage, false, false, 0);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading logo: {ex.Message}");
                }
            }
        }

        private void OnCheckButtonClicked(object? sender, EventArgs e)
        {
            string container = inputEntry.Text.ToUpper().Trim();
            
            if (string.IsNullOrEmpty(container))
                return;

            inputEntry.Text = ""; // clear entry

            if (container == "EXIT")
            {
                Application.Quit();
                return;
            }

            ValidateInput(container);
        }

        private void ValidateInput(string input)
        {
            WriteLine($"Checking: {input}");
            WriteLine("─────────────────────────────────────");

            var result = ContainerValidator.Validate(input);
            WriteLine(result.Message);
            WriteLine("");
        }

        private void WriteLine(string text)
        {
            consoleView.Buffer.Text += text + "\n";
            // Auto-scroll to bottom
            TextIter iter = consoleView.Buffer.EndIter;
            consoleView.ScrollToIter(iter, 0, false, 0, 0);
        }
    }
}