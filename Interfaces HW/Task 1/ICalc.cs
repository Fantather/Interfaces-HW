using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


// Задание 1
// Создайте интерфейс ICalc

// В нём должно быть два метода:
//  ■ int Less(int valueToCompare) — возвращает количество значений меньших, чем valueToCompare;
//  ■ int Greater(int valueToCompare) — возвращает количество значений больших, чем valueToCompare

// Класс, созданный ранее в практическом задании Array, должен имплементировать интерфейс ICalc
// Метод Less — возвращает количество элементов массива меньших, чем valueToCompare
// Метод Greater — возвращает количество элементов массива больших, чем valueToCompare

// Напишите код для тестирования полученной функциональности


namespace Interfaces_HW.Task_1
{
    internal interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }
}
