using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace Hangman
{
    static class FadeInOutMethods
    {
        public static void FadeIn(UIElement element, double durationSeconds)
        {
            if (element == null) return;

            element.Visibility = Visibility.Visible;

            var animation = new DoubleAnimation
            {
                From = 0.0,
                To = 1.0,
                Duration = TimeSpan.FromSeconds(durationSeconds)
            };

            element.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        public static void FadeOut(UIElement element, double durationSeconds, Action onCompleted = null)
        {
            if (element == null) return;

            var animation = new DoubleAnimation
            {
                From = 1.0,
                To = 0.0,
                Duration = TimeSpan.FromSeconds(durationSeconds)
            };

            if (onCompleted != null)
            {
                animation.Completed += (s, e) => onCompleted();
            }

            element.BeginAnimation(UIElement.OpacityProperty, animation);
        }
    }
}
