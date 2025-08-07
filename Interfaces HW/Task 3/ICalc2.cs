using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Задание 3
// Создайте интерфейс ICalc2

// В нём должно быть два метода:
//  ■ int CountDistinct() — возвращает количество уникальных значений в контейнере данных;
//  ■ int EqualToValue(int valueToCompare) — возвращаетколичество значений равных valueToCompare

// Класс, созданный ранее в практическом задании Array, должен имплементировать интерфейс ICalc2
// Метод CountDistinct — возвращает количество уникальных значений в массиве
// Метод EqualToValue — возвращает количество элементов массива равных valueToCompare

// Напишите код для тестирования полученной функциональности.

namespace Interfaces_HW.Task_3
{
    internal interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);
    }
}
