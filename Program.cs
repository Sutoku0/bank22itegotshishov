/* банквская задача.
 * входные данные: cумма и срок вклада 
 * выходные данные: сумма на счету в конце срока
 * банковский процент - дсч
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ОГРОМНЫЙ_КОНСОЛЬ_ЙОУ_ме__шд
{
    internal class Program
    {
        /// <summary>
        /// точка входа и выхода из приложения 
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            //обьявление величины
            Double summa, percent, bonusInDay, bonusTotal;
            string temp;
            int countDays;
            //ввод данных
            summa = 0;
            Console.WriteLine("введите сумму вклада"); // монитор
            temp = Console.ReadLine(); // клавиатура
            try
            {
                summa = Convert.ToDouble(temp);
            }
            catch (Exception)
            {
                Console.WriteLine("Вы ошиблись при вводе суммы счета. Приложение будет завершено");

                Console.ReadKey(true);

                return;
            }

            Console.WriteLine("Введите срок вклада йоу!");

            temp = Console.ReadLine(); // клавиатура
            try
            {
                countDays = Convert.ToInt32(temp);
            }
            catch (Exception)
            {
                Console.WriteLine("Вы ошиблись при вводе суммы счета. Приложение будет завершено");

                Console.ReadKey(true);

                return;
            }

            Console.WriteLine("Ваши данные принятый йоу!");

            //получение банковского % с помощю рандома 
            Random random = new Random();  // Создан обьект 
            percent = 5.25 + random.NextDouble() * (15.86 - 5.25 + 1);
            Console.WriteLine("Вам назначен банковский процент равный = {0:N2}% ", percent);

            //банковские расчеты
            bonusInDay = percent / 100 / 365 * summa; //Доход одного дня

            bonusTotal = bonusInDay * countDays; // Доход за весь период

            summa += bonusTotal;

            //вывод данных
            Console.WriteLine("Сумма вашего дохода  = {0:N2} руб", bonusTotal);
            Console.WriteLine("Сумма на вашем счету = {0:N2} руб", summa);

            Console.ReadKey(true);


        }
    }
}
3