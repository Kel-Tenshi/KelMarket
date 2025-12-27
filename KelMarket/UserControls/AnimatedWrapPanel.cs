using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace KelMarket // Убедитесь, что пространство имен совпадает с вашим проектом
{
    public class AnimatedWrapPanel : Panel
    {
        // Словарь для запоминания предыдущего положения каждого элемента
        private Dictionary<UIElement, Point> _oldPositions = new Dictionary<UIElement, Point>();

        // Свойство длительности анимации
        public TimeSpan AnimationDuration { get; set; } = TimeSpan.FromMilliseconds(300);

        protected override Size MeasureOverride(Size availableSize)
        {
            // Стандартная логика измерения для переноса элементов (Wrap)
            double curX = 0, curY = 0, curLineHeight = 0, maxLineWidth = 0;

            foreach (UIElement child in InternalChildren)
            {
                child.Measure(availableSize);

                if (curX + child.DesiredSize.Width > availableSize.Width)
                {
                    // Перенос на новую строку
                    curX = 0;
                    curY += curLineHeight;
                    curLineHeight = 0;
                }

                curX += child.DesiredSize.Width;
                if (child.DesiredSize.Height > curLineHeight)
                    curLineHeight = child.DesiredSize.Height;

                if (curX > maxLineWidth)
                    maxLineWidth = curX;
            }

            curY += curLineHeight;
            return new Size(maxLineWidth, curY);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double curX = 0, curY = 0, curLineHeight = 0;

            foreach (UIElement child in InternalChildren)
            {
                // Логика вычисления позиции (такая же, как в Measure)
                if (curX + child.DesiredSize.Width > finalSize.Width)
                {
                    curX = 0;
                    curY += curLineHeight;
                    curLineHeight = 0;
                }

                // Новая целевая позиция элемента
                Point newPos = new Point(curX, curY);

                // Вызываем стандартное размещение
                child.Arrange(new Rect(newPos, child.DesiredSize));

                // --- АНИМАЦИЯ ---
                // Проверяем, двигался ли элемент до этого
                if (_oldPositions.ContainsKey(child))
                {
                    Point oldPos = _oldPositions[child];

                    // Если позиция изменилась, запускаем анимацию
                    if (oldPos != newPos)
                    {
                        // Создаем трансформацию смещения
                        TranslateTransform transform = child.RenderTransform as TranslateTransform;
                        if (transform == null)
                        {
                            transform = new TranslateTransform();
                            child.RenderTransform = transform;
                        }

                        // Логика: мы визуально сдвигаем элемент назад на старую позицию...
                        // ...и анимируем сдвиг в 0 (на новую позицию)
                        transform.BeginAnimation(TranslateTransform.XProperty, null);
                        transform.BeginAnimation(TranslateTransform.YProperty, null);

                        transform.X = oldPos.X - newPos.X;
                        transform.Y = oldPos.Y - newPos.Y;

                        DoubleAnimation animX = new DoubleAnimation(0, AnimationDuration) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
                        DoubleAnimation animY = new DoubleAnimation(0, AnimationDuration) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };

                        transform.BeginAnimation(TranslateTransform.XProperty, animX);
                        transform.BeginAnimation(TranslateTransform.YProperty, animY);
                    }
                }

                // Запоминаем текущую позицию для следующего раза
                _oldPositions[child] = newPos;

                curX += child.DesiredSize.Width;
                if (child.DesiredSize.Height > curLineHeight)
                    curLineHeight = child.DesiredSize.Height;
            }

            return finalSize;
        }
    }
}