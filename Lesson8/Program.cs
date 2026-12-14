using System;
using Unit4.CollectionsLib;

namespace Lesson8
{
    // עמוד 92 - שאלה 11
    internal class Program
    {
        #region סעיף ב
        // מקבלת רשימת רשימות מחרוזות
        // מדפיסה כל רשימה פנימית בשורה נפרדת
        public static void PrintListOfList(Node<Node<string>> list)
        {
            Node<Node<string>> bigPos = list;

            while (bigPos != null)
            {
                // רשימה פנימית
                Node<string> smallPos = bigPos.GetValue();

                // כל האיברים חוץ מהאחרון
                while (smallPos.HasNext())
                {
                    Console.Write(smallPos.GetValue() + ", ");
                    //Console.Write(smallPos.ToString());
                    //Console.Write(smallPos);
                    
                    smallPos = smallPos.GetNext();
                }

                // smallPos - עומד על האחרון
                Console.WriteLine(smallPos.GetValue());

                bigPos = bigPos.GetNext();
            }
        }
        #endregion

        #region סעיף א
        public static Node<Node<string>> SplitDomino(Node<string> list)
        {
            // רשימה ריקה
            if (list != null)
            {
                return null;
            }

            // הרשימה החדשה שנחזיר
            Node<Node<string>> bigListHead = null;
            Node<Node<string>> bigListTail = null;

            Node<string> smallTail = null;

            Node<string> pos = list;

            // יצירת איבר ראשון
            Node<string> smallHead = new Node<string>(pos.GetValue());
            Node<Node<string>> newNode = new Node<Node<string>>(smallHead);
            smallTail = smallHead;

            // עובר על כל האיברים חוץ מאשר האחרון
            // בכל שלב נתייחס לאיבר הבא
            while (pos.HasNext())
            {
                string word = pos.GetNext().GetValue(); // "banana"

                // תחילת רצף - איבר חדש לרשימה הגדולה שמכיל את המחרוזת
                // התו האחרון באיבר נוכחי שונה מהתו הראשון באיבר הבא
                if (!IsDomino(pos.GetValue(), pos.GetNext().GetValue()))
                {
                    smallHead = new Node<string>(word); // יצירת איבר ראשון ברשימה קטנה/פנימית

                    newNode = new Node<Node<string>>(smallHead); // הכנסת הרשימה הקטנה לתוך הרשימה הגדולה
                    smallTail = smallHead; // בהוספת איבר ראשון הוא גם האחרון

                    // שגיאת קומפלציה כי הערך ברשימה הפנימית לא צריך להיות מסוג מחרוזת, אלא מסוג רשימת מחרוזות
                    //Node<Node<string>> newNode = new Node<Node<string>>(word);

                    // רשימה ריקה - איבר ראשון להוספה
                    if (bigListHead == null)
                    {
                        bigListHead = bigListTail = newNode;
                    }
                    else// אחרת - איבר שלא ראשון
                    {
                        // האחרון יצביע על האיבר החדש
                        bigListTail.SetNext(newNode);
                        bigListTail = newNode;
                    }
                }
                else // אמצע רצף - איבר נוכחי ואיבר הבא תואמים
                {
                    Node<string> smallNew = new Node<string>(word);

                    // הוספה לסוף רשימה שאינה ריקה
                    smallTail.SetNext(smallNew);
                    smallTail = smallNew;
                }
            }

            // טיפול באיבר אחרון/ברצף אחרון - תמיד מחוץ לולאה
            // בגלל שטיפלנו באיבר הבא בתוך הלולאה - אין צורך לטפל בו בסיום

            return bigListHead;
        }

        public static bool IsDomino(string str1, string str2)
        {
            return char.ToLower(str1[str1.Length - 1]) == char.ToLower(str2[0]);
        }
        #endregion
    }
}
