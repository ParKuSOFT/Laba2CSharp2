using Laba2CSharp2.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2CSharp2
{
    internal class ClassLinkedList: IGenerate<LinkedList<int>>, ISort<LinkedList<int>>
    {
        Random rnd = new Random();

        public LinkedList<int> Generate()
        {
            LinkedList<int> list = new LinkedList<int>();
            for (int i = 0; i < 1000000; i++)
            {
                list.AddLast(rnd.Next(-100, 100));
            }
            return list;
        }

        public void Sort(LinkedList<int> list)
        {
            int firstElement = list.First.Value; // Получаем значение первого элемента
            if (firstElement == 0)
            {
                list.Clear(); // Очищаем список, если первый элемент равен 0
                return;
            }
            LinkedListNode<int> currentNode = list.First.Next; // Начинаем со второго элемента

            while (currentNode != null)
            {
                LinkedListNode<int> nextNode = currentNode.Next; // Сохраняем ссылку на следующий узел

                if (currentNode.Value % firstElement == 0) // Проверяем, делится ли текущий элемент на первый
                {
                    list.Remove(currentNode); // Удаляем текущий узел
                }

                currentNode = nextNode; // Переходим к следующему узлу
            }


            currentNode = list.First.Next; // Начинаем со второго элемента
            LinkedListNode<int> previousNode = list.First;

            while (currentNode != null)
            {
                if ((currentNode.Value % 2) == (previousNode.Value % 2))
                {
                    list.AddBefore(currentNode, 0); // Вставляем 0
                    previousNode = currentNode.Previous;  //Предыдущий теперь добавленный ноль
                    if (currentNode.Next != null)
                        currentNode = currentNode.Next;  // А этот тот же самый элемент
                }
                else
                {
                    previousNode = currentNode; // Переходим к следующему элементу
                }
                if (currentNode.Next != null)
                    currentNode = currentNode.Next;  //Переходим к следующему
                else break;
            }
        }
    }
}
