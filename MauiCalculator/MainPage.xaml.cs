using Microsoft.Maui.Controls;

namespace MauiCalculator;

public partial class MainPage : ContentPage
{
 
    // калькулятор запоминает числа и действия между нажатиями

    // currentValue — это первое число, с которым мы будем что-то делать (например, 5 + ...)
    private double currentValue = 0;

    //это последнее нажатое действие
    private string currentOperator = "";

    private bool isNewNumber = true;

    public MainPage()
    {
        InitializeComponent();
    }


    // когда нажимаем цифру 0–9
    private void OnDigitClicked(object sender, EventArgs e)
    {
        // узнаём какая именно цифра была нажата
        string digit = ((Button)sender).Text;

        if (isNewNumber)
        {
            // показываем цифру на экране
            display.Text = digit;
            isNewNumber = false;
        }
        else
        {
            // если на экране уже 0 заменяем его на новую цифру
            if (display.Text == "0")
                display.Text = digit;
            else
                // иначе просто добавляем цифру в конец
                display.Text += digit;
        }
    }


    private void OnDecimalClicked(object sender, EventArgs e)
    {
        // проверка есть ли точка в числе
        if (!display.Text.Contains("."))
        {
            // если точки нет то добавляем её
            display.Text += ".";
        }
    }


    // когда нажимаем +, −, ×, ÷
    private void OnOperatorClicked(object sender, EventArgs e)
    {
        // узнаём что нажали
        string op = ((Button)sender).Text;

        if (currentOperator != "")
        {
            OnEqualsClicked(sender, e); 
        }

        //запоминаем текущее число как первое число
        currentValue = double.Parse(display.Text);

        currentOperator = op;

        isNewNumber = true;
    }


    private void OnEqualsClicked(object sender, EventArgs e)
    {
        // если ещё не выбран оператор то ничего не делаем
        if (currentOperator == "") return;

        // берём второе число то, что сейчас на экране
        double secondValue = double.Parse(display.Text);

        // переменная для результата
        double result = 0;

        // смотрим какое действие нужно выполнить
        switch (currentOperator)
        {
            case "+": result = currentValue + secondValue; break; // сложение
            case "−": result = currentValue - secondValue; break; // вычитание
            case "×": result = currentValue * secondValue; break; // умножение
            case "÷":
                // деление на ноль ошибка
                if (secondValue == 0)
                {
                    display.Text = "Error"; // показываем ошибку
                    ResetCalculator();      // сбрасываем всё
                    return;                 // прекращаем работу
                }
                result = currentValue / secondValue; // деление
                break;
        }

        // показываем результат на экране
        display.Text = result.ToString();

        // сбрасываем память калькулятора (готов к новому вычислению)
        ResetCalculator();
    }


    //КОГДА НАЖИМАЕМ
    private void OnPercentClicked(object sender, EventArgs e)
    {
        // пробуем превратить текст на экране в число
        if (double.TryParse(display.Text, out double val))
        {
            // делим число на 100 (например, 50 → 0.5)
            display.Text = (val / 100).ToString();
        }
    }


    // КОГДА НАЖИМАЕМ "±" (СМЕНА ЗНАКА)
    private void OnPlusMinusClicked(object sender, EventArgs e)
    {
        // Пробуем превратить текст на экране в число
        if (double.TryParse(display.Text, out double val))
        {
            // Меняем знак: из 5 делаем -5, из -3 делаем 3
            display.Text = (-val).ToString();
        }
    }


    // === КОГДА НАЖИМАЕМ "C" (ОЧИСТИТЬ ВСЁ) ===
    private void OnClearClicked(object sender, EventArgs e)
    {
        // Ставим на экран "0"
        display.Text = "0";

        // Сбрасываем всю память калькулятора
        ResetCalculator();
    }


    // функция сброса
    // в озвращает калькулятор в начальное состояние
    private void ResetCalculator()
    {
        currentValue = 0;        // Забываем первое число
        currentOperator = "";    // Забываем оператор
        isNewNumber = true;      // Готовы к вводу нового числа
    }
}