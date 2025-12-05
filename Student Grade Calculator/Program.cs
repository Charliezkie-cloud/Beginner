using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Student_Grade_Calculator
{
    internal class Program
    {
        static float getPercentage(string label, float percent) 
        {
            Console.Write(label);
            string itemLengthInput = Console.ReadLine();
            int itemLength;

            while (!int.TryParse(itemLengthInput, out itemLength))
            {
                Console.WriteLine("\nError: Please enter a valid number. Please try again.\n");
                Console.Write(label);
                itemLengthInput = Console.ReadLine();
            }

            float totalScore = 0;
            float totalPerfect = 0;
            for (int i = 0; i < itemLength; i++)
            {
                float score, total;
                bool isValid = false;

                while (!isValid)
                {
                    Console.Write("Enter the Score/Total (e.g., 10/20): ");
                    string scoreTotalInput = Console.ReadLine();

                    string[] parts = scoreTotalInput.Split('/');

                    if (parts.Length != 2)
                    {
                        Console.WriteLine("\nError: Input must contain exactly two numbers separated by a forward slash (/). Please try again.\n");
                        continue;
                    }

                    bool scoreSuccess = float.TryParse(parts[0], out score);
                    bool totalSuccess = float.TryParse(parts[1], out total);

                    if (scoreSuccess && totalSuccess)
                    {
                        totalScore += float.Parse(parts[0]);
                        totalPerfect += float.Parse(parts[1]);
                        isValid = true;
                    }
                    else
                    {
                        Console.WriteLine("\nError: One or both inputs were not valid numbers. Please try again.\n");
                    }
                }
            }

            float itemPercent = totalScore / totalPerfect * percent;
            return itemPercent;
        }

        static void Main(string[] args)
        {
            float quiz = getPercentage("How many quizzes? ", 0.20f);
            float project = getPercentage("\nHow many projects? ", 0.40f);
            float exam = getPercentage("\nHow many exams? ", 0.40f);

            double finalGrade = (quiz + project + exam) * 100;
            double roundedFinalGrade = Math.Round(finalGrade);

            string descriptor;
            bool isPassed = true;
            if (roundedFinalGrade >= 90)
            {
                descriptor = "Outstanding";
            }
            else if (roundedFinalGrade >= 85)
            {
                descriptor = "Very Satisfactory";
            }
            else if (roundedFinalGrade >= 80)
            {
                descriptor = "Satisfactory";
            }
            else if (roundedFinalGrade >= 75)
            {
                descriptor = "Fairly Satisfactory";
            }
            else
            {
                isPassed = false;
                descriptor = "Did Not Meet Expectations";
            }
            string remarks = isPassed ? "Passed" : "Failed";

            Console.WriteLine($"\n{"Final Grade", -15}\t{"Rounded Grade", -15}\t{"Remarks", -15}\t{"Descriptor", -15}");
            Console.WriteLine($"{finalGrade.ToString("F2"), -15}\t{roundedFinalGrade, -15}\t{remarks, -15}\t{descriptor, -15}");
        }
    }
}
