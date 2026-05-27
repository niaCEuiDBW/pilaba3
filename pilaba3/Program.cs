using System;

namespace pilaba3
{
    class Program
    {
        static void Main(string[] args)
        {
        
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=======================================================");
                Console.WriteLine("        ЛАБОРАТОРНАЯ РАБОТА №3: АЛГОРИТМЫ СОРТИРОВОК   ");
                Console.WriteLine("=======================================================");
                Console.ResetColor();

                Console.WriteLine("Выберите метод сортировки:");
                Console.WriteLine("1. Пузырьковая сортировка (Bubble Sort)");
                Console.WriteLine("2. Сортировка вставками (Insertion Sort)");
                Console.WriteLine("3. Сортировка выбором (Selection Sort)");
                Console.WriteLine("4. Шейкерная сортировка (Shaker Sort)");
                Console.WriteLine("5. Быстрая сортировка (Quick Sort)");
                Console.WriteLine("6. Сортировка слиянием (Merge Sort)");
                Console.WriteLine("0. Выход из программы");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                if (choice != "1" && choice != "2" && choice != "3" && choice != "4" && choice != "5" && choice != "6")
                {
                    Console.WriteLine("Неверный ввод! Нажмите любую клавишу для повтора...");
                    Console.ReadKey();
                    continue;
                }

              
                Console.Write("Введите размер генерируемого массива: ");
                if (!int.TryParse(Console.ReadLine(), out int size) || size <= 0)
                {
                    Console.WriteLine("Ошибка! Размер массива должен быть положительным числом.");
                    Console.ReadKey();
                    continue;
                }

              
                int[] originalArray = GenerateRandomArray(size);
                int[] arrayToSort = (int[])originalArray.Clone(); 

                Console.Clear();
                Console.WriteLine("=== Исходный массив ===");
                PrintArray(originalArray);

                
                string methodName = "";
                switch (choice)
                {
                    case "1":
                        methodName = "Пузырьковая сортировка";
                        BubbleSort(arrayToSort);
                        break;
                    case "2":
                        methodName = "Сортировка вставками";
                        InsertionSort(arrayToSort);
                        break;
                    case "3":
                        methodName = "Сортировка выбором";
                        SelectionSort(arrayToSort);
                        break;
                    case "4":
                        methodName = "Шейкерная сортировка";
                        ShakerSort(arrayToSort);
                        break;
                    case "5":
                        methodName = "Быстрая сортировка";
                        QuickSort(arrayToSort, 0, arrayToSort.Length - 1);
                        break;
                    case "6":
                        methodName = "Сортировка слиянием";
                        MergeSort(arrayToSort, 0, arrayToSort.Length - 1);
                        break;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n=== Отсортированный массив ({methodName}) ===");
                Console.ResetColor();
                PrintArray(arrayToSort);

                Console.WriteLine("\nНажмите любую клавишу для возврата в главное меню...");
                Console.ReadKey();
            }
        }


        static int[] GenerateRandomArray(int size)
        {
            Random rand = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = rand.Next(-100, 101); 
            }
            return array;
        }

      
        static void PrintArray(int[] array)
        {
            if (array.Length > 100)
            {
                Console.WriteLine("(Массив слишком большой для отображения всех элементов)");
                return;
            }
            Console.WriteLine(string.Join("  ", array));
        }

      
        static void BubbleSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }

      
        static void InsertionSort(int[] array)
        {
            int n = array.Length;
            for (int i = 1; i < n; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j = j - 1;
                }
                array[j + 1] = key;
            }
        }

        
        static void SelectionSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIdx])
                        minIdx = j;
                }
                int temp = array[minIdx];
                array[minIdx] = array[i];
                array[i] = temp;
            }
        }

      
        static void ShakerSort(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;
            while (left < right)
            {
              
                for (int i = left; i < right; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        int temp = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = temp;
                    }
                }
                right--;

               
                for (int i = right; i > left; i--)
                {
                    if (array[i - 1] > array[i])
                    {
                        int temp = array[i];
                        array[i] = array[i - 1];
                        array[i - 1] = temp;
                    }
                }
                left++;
            }
        }

     
        static void QuickSort(int[] array, int minIndex, int maxIndex)
        {
            if (minIndex >= maxIndex) return;

            int pivotIndex = Partition(array, minIndex, maxIndex);
            QuickSort(array, minIndex, pivotIndex - 1);
            QuickSort(array, pivotIndex + 1, maxIndex);
        }

        static int Partition(int[] array, int minIndex, int maxIndex)
        {
            int pivot = array[maxIndex]; 
            int i = minIndex - 1;

            for (int j = minIndex; j < maxIndex; j++)
            {
                if (array[j] < pivot)
                {
                    i++;
                    int temp = array[i];
                    array[i] = array[j];
                    array[j] = temp;
                }
            }
            i++;
            int temp2 = array[i];
            array[i] = array[maxIndex];
            array[maxIndex] = temp2;
            return i;
        }

      
        static void MergeSort(int[] array, int left, int right)
        {
            if (left < right)
            {
                int middle = left + (right - left) / 2;

                MergeSort(array, left, middle);
                MergeSort(array, middle + 1, right);

                Merge(array, left, middle, right);
            }
        }

        static void Merge(int[] array, int left, int middle, int right)
        {
            int n1 = middle - left + 1;
            int n2 = right - middle;

            int[] leftArray = new int[n1];
            int[] rightArray = new int[n2];

            Array.Copy(array, left, leftArray, 0, n1);
            Array.Copy(array, middle + 1, rightArray, 0, n2);

            int i = 0, j = 0;
            int k = left;

            while (i < n1 && j < n2)
            {
                if (leftArray[i] <= rightArray[j])
                {
                    array[k] = leftArray[i];
                    i++;
                }
                else
                {
                    array[k] = rightArray[j];
                    j++;
                }
                k++;
            }

            while (i < n1)
            {
                array[k] = leftArray[i];
                i++;
                k++;
            }

            while (j < n2)
            {
                array[k] = rightArray[j];
                j++;
                k++;
            }
        }
    }
}