public class QuizGame
{
    private List<Question> questions = new List<Question>();
    private int score = 0;

    public void Start()
    {
        LoadQuestions();
        RunQuiz();
        ShowResult();
    }

    void LoadQuestions()
    {
        questions.Add(new Question
        {
            Text = "What is 2 + 2?",
            OptionA = "3",
            OptionB = "5",
            OptionC = "7",
            OptionD = "4",
            CorrectAnswer = 'D'
        });
    }

    void RunQuiz()
    {
        foreach (var q in questions)
        {
            Console.WriteLine(q.Text);
            Console.WriteLine($"A. {q.OptionA}");
            Console.WriteLine($"B. {q.OptionB}");
            Console.WriteLine($"C. {q.OptionC}");
            Console.WriteLine($"D. {q.OptionD}");

            char answer = GetValidAnswer();

            if (answer == q.CorrectAnswer)
            {
                score++;
                Console.WriteLine("Correct!\n");
            }
            else
            {
                Console.WriteLine("Wrong!\n");
            }
        }
    }

    char GetValidAnswer()
    {
        while (true)
        {
            Console.Write("Your answer (A-D): ");
            string input = Console.ReadLine().ToUpper();

            if (input.Length == 1 && "ABCD".Contains(input))
            {
                return input[0];
            }

            Console.WriteLine("Invalid Input. Try Again.");
        }
    }

    void ShowResult()
    {
        Console.WriteLine($"Score: {score}/{questions.Count}");

        if (score == questions.Count)
        {
            Console.WriteLine("Excellent");
        }
        else if (score >= 3)
        {
            Console.WriteLine("Good");
        }
        else
        {
            Console.WriteLine("Needs Improvement");
        }
    }
}