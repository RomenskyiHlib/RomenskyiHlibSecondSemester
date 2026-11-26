using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Hangman
{
    class AnimationMethods
    {
        private DispatcherTimer timer;
        private int currentFrameIndex = 0;
        private List<BitmapImage> images = new List<BitmapImage>();
        private Image image;
        public void HangmanAnimation(int n, int numberI,string picturePath)
        {
            images.Clear();
            for (int i = numberI; i <= n; i++)
            {
                var uri = new Uri($"pack://application:,,,/Images/{picturePath}{i}.png", UriKind.Absolute);
                var bitmap = new BitmapImage(uri);


                bitmap.Freeze();
                images.Add(bitmap);
                
            }
        }
        public void SetupTimer(int milliSec, Image img)
        {
            image = img;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(milliSec);
            timer.Tick += TimerTick;
            timer.Start();
        }

        public void TimerTick(object sender, EventArgs e)
        {
            if (images.Count == 0) return;
            image.Source = images[currentFrameIndex];
            currentFrameIndex = (currentFrameIndex + 1) % images.Count;
        }

        public void SetupTimerOneRound(int milliSec, Image img)
        {
            image = img;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(milliSec);
            timer.Tick += TimerTickOneRound;
            timer.Start();
        }

        public void TimerTickOneRound(object sender, EventArgs e)
        {
            if (images.Count == 0) return;
            image.Source = images[currentFrameIndex];
            if (currentFrameIndex >= images.Count - 1)
            {
                timer.Stop();
                return;
            }
            currentFrameIndex++;
        }

        public (int,int) TimerStop(int n,int i)
        {
            int newI = n;
            int newN = newI + 2;
            timer.Stop();
            currentFrameIndex = 0;
            return (newI, newN); 
        }
    }
}
