using System;
using Unit4.CollectionsLib;

namespace Lesson8
{
    class Station
    {
        private int x;
        private int y;

        public Station(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        // נניח שקיים
        public double Distance(Station other)
        {
            return 0;
        }
    }
    internal class BusRoute
    {
        // אוסף של תחנות
        private Node<Station> head;
        private Node<Station> tail;

        // מערך
        // רשימה חד/דו כיוונית/מעגלית
        // תור
        // מחסנית
        // עץ בינארי, עץ חיפוש בינארי

        // O(1)
        public BusRoute(Station first, Station second)
        {
            head = new Node<Station>(first, new Node<Station>(second));
            tail = head.GetNext();
        }

        // O(1)
        public void AddStation(Station newStation)
        {
            Node<Station> newNode = new Node<Station>(newStation);
            tail.SetNext(newNode);
            tail = newNode;
        }

        // O(n)
        public double RouteLength()
        {
            double length = 0;

            Node<Station> pos = head;
            while (pos.GetNext() != null) // pos.HasNext() - כי לאחרון אין נקסט
            {
                Station current = pos.GetValue();// תחנה נוכחית
                length += current.Distance(pos.GetNext().GetValue());

                pos = pos.GetNext();
            }

            return length;
        }

        static void Main(string[] args)
        {
            BusRoute route = new BusRoute(new Station(0, 2), new Station(1, 4));
            route.AddStation(new Station(5, 4));
            route.AddStation(new Station(3, 1));
            route.AddStation(new Station(5, 0));
            Console.WriteLine(route.RouteLength());
        }
    }
}
