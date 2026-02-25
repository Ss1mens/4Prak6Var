using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4prakVar6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBoxFunctions_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateFunction();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBoxX_TextChanged(object sender, EventArgs e)
        {
            CalculateFunction();
        }
        private void CalculateFunction()
        {
            // Проверяем, выбран ли какой-нибудь элемент в ListBox
            if (listBoxFunctions.SelectedItem == null)
            {
                textBoxResult.Text = "Выберите функцию";
                return;
            }

            // Получаем выбранную функцию в виде строки
            string selectedFunction = listBoxFunctions.SelectedItem.ToString();

            // Пытаемся преобразовать введённое значение в число
            if (!double.TryParse(textBoxX.Text, out double x))
            {
                textBoxResult.Text = "Ошибка ввода";
                return;
            }

            double result = 0;

            // Вычисляем в зависимости от выбранной функции
            switch (selectedFunction)
            {
                case "Тангенс":
                    // Важно: Math.Tan принимает радианы
                    // Если нужны градусы, конвертируем: x * Math.PI / 180
                    result = Math.Tan(x * Math.PI / 180); // предполагаем, что x в градусах
                    break;

                case "Синус":
                    result = Math.Sin(x * Math.PI / 180); // градусы → радианы
                    break;

                case "Логарифм":
                    if (x <= 0)
                    {
                        textBoxResult.Text = "x должно быть > 0";
                        return;
                    }
                    result = Math.Log(x); // натуральный логарифм
                    break;

                default:
                    textBoxResult.Text = "Неизвестная функция";
                    return;
            }

            // Выводим результат с форматированием (до 4 знаков)
            textBoxResult.Text = result.ToString("0.####");
        }

    }
}
