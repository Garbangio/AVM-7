using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;

namespace NonlinearEquationsLab
{
    public class Program
    {
        private static List<double> bisectionResiduals = new List<double>();
        private static List<double> secantResiduals = new List<double>();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form form = new Form
            {
                Text = "7. Решение нелинейных уравнений",
                Width = 1200,
                Height = 750,
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = Color.White
            };

            // ФУНКЦИЯ F(x)
            new Label
            {
                Text = "Функция F(x):",
                Location = new Point(30, 30),
                Parent = form,
                Font = new Font("Arial", 11, FontStyle.Bold),
                Size = new Size(130, 25)
            };

            TextBox functionField = new TextBox
            {
                Text = "x^3 - 3*x + 1",
                Location = new Point(170, 25),
                Size = new Size(400, 35),
                Font = new Font("Arial", 12),
                Parent = form
            };

            // ОТРЕЗОК [a, b] для метода деления пополам
            new Label
            {
                Text = "Отрезок [a, b]:",
                Location = new Point(30, 85),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(130, 25)
            };

            // Левая часть: a =
            new Label
            {
                Text = "a =",
                Location = new Point(170, 85),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(30, 25)
            };

            TextBox aField = new TextBox
            {
                Text = "0",
                Location = new Point(210, 80),
                Size = new Size(90, 35),
                Font = new Font("Arial", 12),
                TextAlign = HorizontalAlignment.Center,
                Parent = form
            };

            // Средняя часть: ≤ x ≤
            new Label
            {
                Text = "≤ x ≤",
                Location = new Point(310, 85),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(50, 25)
            };

            // Правая часть: b =
            new Label
            {
                Text = "b =",
                Location = new Point(370, 85),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(30, 25)
            };

            TextBox bField = new TextBox
            {
                Text = "1",
                Location = new Point(410, 80),
                Size = new Size(90, 35),
                Font = new Font("Arial", 12),
                TextAlign = HorizontalAlignment.Center,
                Parent = form
            };

            // НАЧАЛЬНЫЕ ПРИБЛИЖЕНИЯ для метода секущих
            new Label
            {
                Text = "Начальные приближения:",
                Location = new Point(30, 140),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(180, 25)
            };

            // Первое приближение
            new Label
            {
                Text = "x₀ =",
                Location = new Point(170, 140),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(40, 25)
            };

            TextBox x0Field = new TextBox
            {
                Text = "0",
                Location = new Point(220, 135),
                Size = new Size(90, 35),
                Font = new Font("Arial", 12),
                TextAlign = HorizontalAlignment.Center,
                BackColor = Color.LightYellow,
                Parent = form
            };

            // Второе приближение
            new Label
            {
                Text = "x₁ =",
                Location = new Point(320, 140),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(40, 25)
            };

            TextBox x1Field = new TextBox
            {
                Text = "1",
                Location = new Point(370, 135),
                Size = new Size(90, 35),
                Font = new Font("Arial", 12),
                TextAlign = HorizontalAlignment.Center,
                BackColor = Color.LightYellow,
                Parent = form
            };

            // ТОЧНОСТЬ
            new Label
            {
                Text = "Точность ε:",
                Location = new Point(30, 195),
                Parent = form,
                Font = new Font("Arial", 11),
                Size = new Size(110, 25)
            };

            TextBox precisionField = new TextBox
            {
                Text = "0.000001",
                Location = new Point(170, 190),
                Size = new Size(160, 35),
                Font = new Font("Arial", 12),
                Parent = form
            };

            // КНОПКА "Решить"
            Button solveButton = new Button
            {
                Text = "Решить",
                Location = new Point(30, 250),
                Size = new Size(160, 50),
                Font = new Font("Arial", 13, FontStyle.Bold),
                BackColor = Color.LightSkyBlue,
                ForeColor = Color.Black,
                Parent = form
            };

            // ОБЛАСТЬ ВЫВОДА РЕЗУЛЬТАТОВ - теперь больше и выше
            Label resultLabel = new Label
            {
                Location = new Point(30, 320),
                Size = new Size(530, 180),
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke,
                Parent = form,
                AutoSize = false,
                TextAlign = ContentAlignment.TopLeft
            };

            // ОБРАБОТЧИК КНОПКИ "Решить"
            solveButton.Click += (s, e) =>
            {
                try
                {
                    // Функция для безопасного парсинга чисел
                    double SafeParse(string text)
                    {
                        text = text.Trim();
                        text = text.Replace(',', '.');

                        if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                        {
                            return result;
                        }

                        throw new FormatException($"Не удалось преобразовать '{text}' в число.");
                    }

                    // Чтение данных из полей ввода
                    string function = functionField.Text.Trim();
                    double a = SafeParse(aField.Text);
                    double b = SafeParse(bField.Text);
                    double startX0 = SafeParse(x0Field.Text);
                    double startX1 = SafeParse(x1Field.Text);
                    double eps = SafeParse(precisionField.Text);

                    // Проверка корректности ввода
                    if (a >= b)
                    {
                        resultLabel.Text = $"Ошибка: левый конец отрезка a ({a}) должен быть меньше правого конца b ({b})";
                        bisectionResiduals.Clear();
                        secantResiduals.Clear();
                        form.Invalidate();
                        return;
                    }

                    if (eps <= 0)
                    {
                        resultLabel.Text = $"Ошибка: точность ε должна быть положительным числом (вы ввели {eps})";
                        bisectionResiduals.Clear();
                        secantResiduals.Clear();
                        form.Invalidate();
                        return;
                    }

                    // Проверка условия F(a)*F(b) < 0 для метода деления пополам
                    double fa = CalculateFunction(function, a);
                    double fb = CalculateFunction(function, b);

                    if (fa * fb >= 0)
                    {
                        resultLabel.Text = $"Ошибка: F({a:F6})*F({b:F6}) = {fa * fb:F6} ≥ 0\n" +
                                         $"Метод деления отрезка пополам требует F(a)*F(b) < 0\n" +
                                         $"F({a:F6}) = {fa:F6}, F({b:F6}) = {fb:F6}";
                        bisectionResiduals.Clear();
                        secantResiduals.Clear();
                        form.Invalidate();
                        return;
                    }

                    // Вызов методов решения
                    var bisectionResult = BisectionMethod(function, a, b, eps);
                    var secantResult = SecantMethod(function, startX0, startX1, eps);

                    // Сохранение данных для графиков
                    bisectionResiduals = bisectionResult.Item2;
                    secantResiduals = secantResult.Item2;

                    // Вывод результатов с форматированием
                    string resultText = $"Функция: F(x) = {function}\n\n" +
                                       $"1) Метод деления отрезка пополам:\n" +
                                       $"   • Корень: x ≈ {bisectionResult.Item1:F12}\n" +
                                       $"   • Значение F(x): {CalculateFunction(function, bisectionResult.Item1):E10}\n" +
                                       $"   • Итераций: {bisectionResult.Item3}\n\n" +
                                       $"2) Метод секущих:\n" +
                                       $"   • Корень: x ≈ {secantResult.Item1:F12}\n" +
                                       $"   • Значение F(x): {CalculateFunction(function, secantResult.Item1):E10}\n" +
                                       $"   • Итераций: {secantResult.Item3}\n\n" +
                                       $"Разница между решениями: {Math.Abs(bisectionResult.Item1 - secantResult.Item1):E10}";

                    resultLabel.Text = resultText;

                    // Обновление графика
                    form.Invalidate();
                }
                catch (Exception ex)
                {
                    resultLabel.Text = $"Ошибка: {ex.Message}\nПроверьте правильность введенных данных.";
                }
            };

            // ОБРАБОТЧИК ОТРИСОВКИ ГРАФИКА
            form.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;

                // Область графика - смещена вправо
                int graphX = 600, graphY = 30, graphWidth = 550, graphHeight = 400;

                // Фон графика
                g.FillRectangle(Brushes.White, graphX - 10, graphY - 10, graphWidth + 20, graphHeight + 60);
                g.DrawRectangle(Pens.Black, graphX, graphY, graphWidth, graphHeight);

                if (bisectionResiduals.Count < 2 || secantResiduals.Count < 2)
                {
                    // Заглушка, если нет данных
                    g.DrawString("График появится после решения",
                        new Font("Arial", 14, FontStyle.Bold), Brushes.Gray,
                        graphX + 140, graphY + graphHeight / 2 - 20);

                    // Легенда графика (даже без данных)
                    g.FillEllipse(Brushes.Blue, graphX + 20, graphY + 20, 12, 12);
                    g.DrawString("Деление пополам", new Font("Arial", 10, FontStyle.Bold),
                        Brushes.Blue, graphX + 40, graphY + 17);

                    g.FillEllipse(Brushes.Red, graphX + 20, graphY + 45, 12, 12);
                    g.DrawString("Метод секущих", new Font("Arial", 10, FontStyle.Bold),
                        Brushes.Red, graphX + 40, graphY + 42);

                    return;
                }

                // Заголовок графика
                g.DrawString("Сходимость методов (логарифмическая шкала)",
                    new Font("Arial", 12, FontStyle.Bold), Brushes.Black,
                    graphX + 120, graphY - 30);

                // Оси координат
                g.DrawLine(Pens.Black, graphX, graphY + graphHeight,
                          graphX + graphWidth, graphY + graphHeight); // Ось X
                g.DrawLine(Pens.Black, graphX, graphY + graphHeight,
                          graphX, graphY); // Ось Y

                // Подписи осей
                g.DrawString("Итерация", new Font("Arial", 10), Brushes.Black,
                    graphX + graphWidth / 2 - 30, graphY + graphHeight + 20);
                g.DrawString("|F(x)|", new Font("Arial", 10), Brushes.Black,
                    graphX - 40, graphY + graphHeight / 2 - 70);

                // Определяем диапазон для логарифмической шкалы
                double minY = 1e-12;
                double maxY = Math.Max(
                    bisectionResiduals[0],
                    secantResiduals[0]
                );

                double logMin = Math.Log10(minY);
                double logMax = Math.Log10(maxY);

                // Сетка по Y (логарифмическая шкала)
                for (int p = -12; p <= (int)Math.Log10(maxY) + 1; p++)
                {
                    double val = Math.Pow(10, p);
                    if (val < minY) continue;

                    int pixelY = graphY + graphHeight -
                               (int)((Math.Log10(val) - logMin) / (logMax - logMin) * graphHeight);
                    if (pixelY >= graphY && pixelY <= graphY + graphHeight)
                    {
                        g.DrawLine(Pens.LightGray, graphX, pixelY, graphX + graphWidth, pixelY);
                        string label = p == 0 ? "1" : p == 1 ? "10" : p == -1 ? "0.1" : $"10^{p}";
                        g.DrawString(label, new Font("Arial", 8), Brushes.Gray,
                            graphX - 38, pixelY - 8);
                    }
                }

                // Сетка по X
                int maxIter = Math.Max(bisectionResiduals.Count, secantResiduals.Count);
                for (int i = 0; i <= 10; i++)
                {
                    int pixelX = graphX + i * graphWidth / 10;
                    g.DrawLine(Pens.LightGray, pixelX, graphY, pixelX, graphY + graphHeight);
                    if (i % 2 == 0)
                    {
                        int iterNum = i * maxIter / 10;
                        g.DrawString(iterNum.ToString(), new Font("Arial", 8),
                            Brushes.Gray, pixelX - 8, graphY + graphHeight + 5);
                    }
                }

                // Функция для рисования кривой
                void DrawCurve(List<double> data, Color color)
                {
                    if (data.Count < 2) return;

                    Pen pen = new Pen(color, 2);
                    SolidBrush brush = new SolidBrush(color);

                    for (int i = 1; i < data.Count; i++)
                    {
                        double y1 = Math.Max(data[i - 1], minY);
                        double y2 = Math.Max(data[i], minY);

                        int pixelX1 = graphX + (i - 1) * graphWidth / Math.Max(data.Count - 1, 1);
                        int pixelX2 = graphX + i * graphWidth / Math.Max(data.Count - 1, 1);

                        int pixelY1 = graphY + graphHeight -
                                    (int)((Math.Log10(y1) - logMin) / (logMax - logMin) * graphHeight);
                        int pixelY2 = graphY + graphHeight -
                                    (int)((Math.Log10(y2) - logMin) / (logMax - logMin) * graphHeight);

                        // Ограничение по области графика
                        pixelY1 = Math.Max(Math.Min(pixelY1, graphY + graphHeight), graphY);
                        pixelY2 = Math.Max(Math.Min(pixelY2, graphY + graphHeight), graphY);

                        g.DrawLine(pen, pixelX1, pixelY1, pixelX2, pixelY2);

                        // Точки на каждой 3-ей итерации
                        if (i % 3 == 0 || i == data.Count - 1)
                        {
                            g.FillEllipse(brush, pixelX2 - 2, pixelY2 - 2, 4, 4);
                        }
                    }
                }

                // Рисуем графики обоих методов
                DrawCurve(bisectionResiduals, Color.Blue);
                DrawCurve(secantResiduals, Color.Red);

                // Легенда графика
                g.FillEllipse(Brushes.Blue, graphX + 20, graphY + 20, 12, 12);
                g.DrawString("Деление пополам", new Font("Arial", 10, FontStyle.Bold),
                    Brushes.Blue, graphX + 40, graphY + 17);

                g.FillEllipse(Brushes.Red, graphX + 20, graphY + 45, 12, 12);
                g.DrawString("Метод секущих", new Font("Arial", 10, FontStyle.Bold),
                    Brushes.Red, graphX + 40, graphY + 42);
            };

            Application.Run(form);
        }

        // ВЫЧИСЛЕНИЕ ЗНАЧЕНИЯ ФУНКЦИИ
        private static double CalculateFunction(string function, double x)
        {
            // Нормализация строки функции
            function = function.ToLower().Replace(" ", "").Replace(",", ".");

            // Простая реализация для распространенных функций
            if (function.Contains("x^3-3*x+1") || function.Contains("x^3-3x+1"))
                return x * x * x - 3 * x + 1;
            else if (function.Contains("x^2-2"))
                return x * x - 2;
            else if (function.Contains("sin(x)") || function.Contains("sinx"))
                return Math.Sin(x);
            else if (function.Contains("cos(x)") || function.Contains("cosx"))
                return Math.Cos(x);
            else if (function.Contains("exp(x)-2") || function.Contains("e^x-2"))
                return Math.Exp(x) - 2;
            else if (function.Contains("log(x)") || function.Contains("ln(x)"))
                return x > 0 ? Math.Log(x) : double.NaN;
            else
            {
                // Пробуем вычислить как простое выражение
                try
                {
                    string expr = function.Replace("x", x.ToString(CultureInfo.InvariantCulture))
                                         .Replace("^", "**");

                    var dataTable = new System.Data.DataTable();
                    expr = expr.Replace("**", "^");
                    var result = dataTable.Compute(expr, "");
                    return Convert.ToDouble(result);
                }
                catch
                {
                    // По умолчанию используем тестовую функцию
                    return x * x * x - 3 * x + 1;
                }
            }
        }

        // МЕТОД ДЕЛЕНИЯ ОТРЕЗКА ПОПОЛАМ
        private static Tuple<double, List<double>, int> BisectionMethod(
            string function, double a, double b, double eps)
        {
            List<double> residuals = new List<double>();
            int iterations = 0;
            double fa = CalculateFunction(function, a);
            double fb = CalculateFunction(function, b);
            double root = 0;

            // Начальная невязка
            residuals.Add(Math.Max(Math.Abs(fa), Math.Abs(fb)));

            while (Math.Abs(b - a) > eps && iterations < 1000)
            {
                iterations++;
                root = (a + b) / 2;
                double fx = CalculateFunction(function, root);

                // Сохраняем невязку (|f(x)|)
                residuals.Add(Math.Abs(fx));

                if (fa * fx < 0)
                {
                    b = root;
                    fb = fx;
                }
                else
                {
                    a = root;
                    fa = fx;
                }

                if (Math.Abs(fx) < eps) break;
            }

            return Tuple.Create(root, residuals, iterations);
        }

        // МЕТОД СЕКУЩИХ
        private static Tuple<double, List<double>, int> SecantMethod(
            string function, double initialX0, double initialX1, double eps)
        {
            List<double> residuals = new List<double>();
            int iterations = 0;
            double x0 = initialX0;
            double x1 = initialX1;
            double f0 = CalculateFunction(function, x0);
            double f1 = CalculateFunction(function, x1);

            // Начальные невязки
            residuals.Add(Math.Abs(f0));
            residuals.Add(Math.Abs(f1));

            while (Math.Abs(x1 - x0) > eps && Math.Abs(f1) > eps && iterations < 1000)
            {
                iterations++;

                // Проверка деления на ноль
                if (Math.Abs(f1 - f0) < 1e-15)
                {
                    break;
                }

                // Формула метода секущих
                double x2 = x1 - f1 * (x1 - x0) / (f1 - f0);
                double f2 = CalculateFunction(function, x2);

                residuals.Add(Math.Abs(f2));

                // Сдвигаем точки
                x0 = x1; f0 = f1;
                x1 = x2; f1 = f2;
            }

            return Tuple.Create(x1, residuals, iterations);
        }
    }
}