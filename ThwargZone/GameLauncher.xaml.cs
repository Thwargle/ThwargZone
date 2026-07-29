using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ThwargZone
{
    /// <summary>
    /// Interaction logic for GameLauncher.xaml
    /// </summary>
    public partial class GameLauncher : Window
    {
        public GameLauncherViewModel ViewModel { get; }

        public GameLauncher()
        {
            InitializeComponent();

            ViewModel = new GameLauncherViewModel();
            DataContext = ViewModel;

            ThwargZone.AppSettings.WpfWindowPlacementSetting.Persist(this);
            
            // Update title when window is loaded
            Loaded += (s, e) => UpdateWindowTitle();
            
            // Update title when window is activated (shown)
            Activated += (s, e) => UpdateWindowTitle();

            // fix menu alignment
            var menuDropAlignmentField = typeof(SystemParameters).GetField("_menuDropAlignment", BindingFlags.NonPublic | BindingFlags.Static);
            Action setAlignmentValue = () => {
                if (SystemParameters.MenuDropAlignment && menuDropAlignmentField != null) menuDropAlignmentField.SetValue(null, false);
            };
            setAlignmentValue();
            SystemParameters.StaticPropertyChanged += (sender, e) => { setAlignmentValue(); };

            imgBackgroundImage.ImageSource = GetCurrentBackground();

            imgButton.Source = GetButtonFace(GetCurrentButtonFace(), ButtonState.Active);

            imgButton.MouseEnter += ImgButton_MouseEnter;
            imgButton.MouseLeave += ImgButton_MouseLeave;
            imgButton.MouseUp += ImgButton_MouseUp;
            imgButton.MouseDown += ImgButton_MouseDown;
        }
        
        private void UpdateWindowTitle()
        {
            var serverName = Properties.Settings.Default.ServerName;
            if (!string.IsNullOrEmpty(serverName))
            {
                this.Title = $"ThwargZone - Asheron's Call - {serverName}";
            }
            else
            {
                this.Title = "ThwargZone - Asheron's Call";
            }

            imgBackgroundImage.ImageSource = GetCurrentBackground();
        }
        
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                try
                {
                    this.DragMove();
                }
                catch (InvalidOperationException)
                {
                    // Ignore if DragMove cannot be called
                }
            }
        }
        
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ImgButton_MouseEnter(object sender, MouseEventArgs e)
        {
            imgButton.Source = GetButtonFace(GetCurrentButtonFace(), ButtonState.Hovered);
        }

        private void ImgButton_MouseLeave(object sender, MouseEventArgs e)
        {
            imgButton.Source = GetButtonFace(GetCurrentButtonFace(), ButtonState.Active);
        }

        private void ImgButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            imgButton.Source = GetButtonFace(GetCurrentButtonFace(), ButtonState.Clicked);

            ViewModel.PlayCommand.Execute(sender);
        }

        private void ImgButton_MouseUp(object sender, MouseButtonEventArgs e)
        {
            imgButton.Source = GetButtonFace(GetCurrentButtonFace(), ButtonState.Hovered);
        }

        private const int imgButtonSizeWidth = 155;
        private const int imgButtonSizeHeight = 83;

        private enum ButtonState : int
        {
            Active,
            Hovered,
            Clicked,
            Disabled
        }

        private enum ButtonFace : int
        {
            Play,
            Downloading
        }

        private static readonly BitmapImage imgButton_SpriteStrip_Play = new(new Uri("pack://application:,,,/Assets/Bitmap2615.bmp"));
        private static readonly BitmapImage imgButton_SpriteStrip_Downloading = new(new Uri("pack://application:,,,/Assets/Bitmap2663.bmp"));

        private CroppedBitmap GetButtonFace(ButtonFace buttonFace, ButtonState buttonState)
        {
            // Load the original image
            BitmapImage originalBitmap;
            switch (buttonFace)
            {
                case ButtonFace.Downloading:
                    originalBitmap = imgButton_SpriteStrip_Downloading;
                    break;
                case ButtonFace.Play:
                default:
                    originalBitmap = imgButton_SpriteStrip_Play;
                    break;
            }

            // Create a CroppedBitmap
            Int32Rect cropRegion = new Int32Rect((imgButtonSizeWidth * (int)buttonState), 0, imgButtonSizeWidth, imgButtonSizeHeight); // X, Y, Width, Height
            CroppedBitmap croppedBitmap = new CroppedBitmap(originalBitmap, cropRegion);

            // Create an ImageBrush and set its ImageSource
            ImageBrush imageBrush = new ImageBrush(croppedBitmap);

            // Apply the ImageBrush to the button's background
            //imgButton.Background = imageBrush;
            imageBrush.Freeze();

            return croppedBitmap;
        }

        private ButtonFace GetCurrentButtonFace()
        {
            return ButtonFace.Play;
        }

        private static readonly BitmapImage imgBackgroundImage_PvE = new(new Uri("pack://application:,,,/Assets/Bitmap2614.bmp"));
        private static readonly BitmapImage imgBackgroundImage_PvP = new(new Uri("pack://application:,,,/Assets/Bitmap2614_PK.bmp"));

        private BitmapImage GetCurrentBackground()
        {
            var serverType = Properties.Settings.Default.ServerType ?? "PvE";

            // Return appropriate background based on server type
            if (serverType.Equals("PvP", StringComparison.OrdinalIgnoreCase) ||
                serverType.Equals("PK", StringComparison.OrdinalIgnoreCase))
            {
                return imgBackgroundImage_PvP;
            }

            return imgBackgroundImage_PvE;
        }
    }
}

