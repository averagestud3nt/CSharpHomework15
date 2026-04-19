using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace ConsoleApp1
{
    internal class ClassWorkExam1
    {
        static void Main(string[] args)
        {
            //Server server = new Server().OpenToLoginStorage();
            //server.XMLserializer = new XmlSerializer(typeof(User[]));
            //server.XMLserializer.Serialize(server.server, new User[1]);
            //User[] users = (User[])server.XMLserializer.Deserialize(server.server);


            // -- 

            //Quiz[][] quizTypes = new Quiz[3][];
            //quizTypes[0] = new Quiz[1];
            //quizTypes[1] = new Quiz[1];
            //quizTypes[2] = new Quiz[1];

            //Server server = new Server().CreateQuizStorage();
            //server.JSONFormatter = new DataContractJsonSerializer(typeof(Quiz[][]));
            //server.JSONFormatter.WriteObject(server.server, quizTypes);
            //server.server.Close();

            // -- 

            //QuizStats[] stats = new QuizStats[1];

            //Server server = new Server().CreateQuizStatsStorage();
            //server.XMLserializer = new XmlSerializer(typeof(QuizStats[]));
            //server.XMLserializer.Serialize(server.server, stats);
            //server.server.Close();

            // --


            User user = new User().InitiateUserCreation();

            QuizStats personalStats = user.LogStats();

            personalStats.SaveToServer();

            int programChoice = -1;

            while (programChoice != 0)
            {
                Console.WriteLine("Quiz");
                Console.WriteLine("Start quiz - 1, see result of previous quiz - 2, top 20 - 3, change settings - 4, create quizes - 5 exit - 0");
                programChoice = int.Parse(Console.ReadLine());
                int chosenTopic = 0;
                Server quizServer;
                Quiz[] temp;
                switch (programChoice)
                {
                    case 1:
                        Console.WriteLine("Select the topic:");
                        Console.WriteLine("Geography - 1, History - 2, Biology - 3");
                        chosenTopic = int.Parse(Console.ReadLine());
                        quizServer = new Server().OpenToQuizStorage();
                        quizServer.JSONFormatter = new DataContractJsonSerializer(typeof(Quiz[][]));
                        Quiz[][] GameQuizes = (Quiz[][])quizServer.JSONFormatter.ReadObject(quizServer.server);
                        quizServer.server.Close();

                        int amountOfQuizes;
                        switch (chosenTopic)
                        {

                            case 1:
                                personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizType = "Geography";

                                amountOfQuizes = 0;
                                if (GameQuizes[0].Length <= 20)
                                {
                                    amountOfQuizes = GameQuizes[0].Length;
                                }
                                else
                                {
                                    amountOfQuizes = 20;
                                }

                                temp = GameQuizes[0];
                                Random.Shared.Shuffle(temp);

                                Quiz[] geographyQuizes = temp.Take(amountOfQuizes).ToArray();

                                Console.WriteLine("So it Begins!");
                                for (int i = 0; i < amountOfQuizes; i++)
                                {
                                    personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizesCompleted++;
                                    Console.WriteLine(geographyQuizes[i].mainQuiz.MainQuestion);
                                    if (geographyQuizes[i].mainQuiz.StrictAnswer)
                                    {
                                        Console.WriteLine("(Have to choose all correct answers)");
                                    }
                                    else
                                    {
                                        Console.WriteLine("(only one correct is needed)");
                                    }

                                    string[] shuffledAnswers = geographyQuizes[i].mainQuiz.Answers;
                                    Random.Shared.Shuffle(shuffledAnswers);

                                    for (int j = 0; j < geographyQuizes[i].mainQuiz.Answers.Length; j++)
                                    {
                                        if ((j + 1) % 2 == 0)
                                        {
                                            Console.Write("\t");
                                        }
                                        else
                                        {
                                            Console.Write("\n");
                                        }
                                        Console.Write($"{j + 1}.{(shuffledAnswers[j]), -20}");
                                    }
                                    Console.WriteLine();
                                    Console.WriteLine("Choose answer | answers:");
                                    if (geographyQuizes[i].mainQuiz.StrictAnswer)
                                    {
                                        int[] chosenAnswers = new int[geographyQuizes[i].mainQuiz.TrueAnswers.Length];
                                        int correctAnwers = 0;
                                        for (int j = 0; j < geographyQuizes[i].mainQuiz.TrueAnswers.Length; j++)
                                        {
                                            chosenAnswers[j] = int.Parse(Console.ReadLine());
                                            for (int k = 0; k < geographyQuizes[i].mainQuiz.TrueAnswers.Length; k++)
                                            {
                                                if (geographyQuizes[i].mainQuiz.Answers[chosenAnswers[j]-1] == geographyQuizes[i].mainQuiz.TrueAnswers[k])
                                                {
                                                    correctAnwers++;
                                                    break;
                                                }
                                            }
                                        }
                                        if (correctAnwers == geographyQuizes[i].mainQuiz.TrueAnswers.Length)
                                        {
                                            personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers++;
                                            personalStats.OverallAnsers++;
                                            Console.WriteLine("All chosen answers are correct (+)");
                                            Console.Write("Answers:"); 
                                            for (int j = 0; j < geographyQuizes[i].mainQuiz.TrueAnswers.Length; j++)
                                            {
                                                Console.Write(geographyQuizes[i].mainQuiz.TrueAnswers[j] + ";");
                                            }
                                            Console.WriteLine();

                                        }
                                        else
                                        {
                                            Console.WriteLine("All chosen answers are incorrect (-)");
                                        }

                                    }
                                    else
                                    {
                                        int chosenAnswer = int.Parse(Console.ReadLine());
                                        bool correctAnswer = false;
                                        for (int k = 0; k < geographyQuizes[i].mainQuiz.TrueAnswers.Length; k++)
                                        {
                                            if (geographyQuizes[i].mainQuiz.Answers[chosenAnswer - 1] == geographyQuizes[i].mainQuiz.TrueAnswers[k])
                                            {
                                                correctAnswer = true;
                                                personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers++;
                                                personalStats.OverallAnsers++;
                                                Console.WriteLine("The answer is correct (+)\n");
                                                Console.Write("Answer(s):");
                                                for (int j = 0; j < geographyQuizes[i].mainQuiz.TrueAnswers.Length; j++)
                                                {
                                                    Console.Write(geographyQuizes[i].mainQuiz.TrueAnswers[j] + ",");
                                                }
                                                Console.WriteLine();
                                                break;
                                            }
                                        }
                                        if(!correctAnswer)
                                        {
                                            Console.WriteLine("The answer is incorrect (-)");
                                        }

                                    }
                                    Console.WriteLine("\n---");
                                }
                                Console.WriteLine("Quiz is finished");
                                Console.WriteLine($"Stats: total quizes - {personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizesCompleted}, total correct answers - {personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers}");
                                personalStats.CyclePreviousStats();
                                personalStats.SaveToServer();
                                break;
                            case 2:
                                personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizType = "History";

                                amountOfQuizes = 0;
                                if (GameQuizes[1].Length <= 20)
                                {
                                    amountOfQuizes = GameQuizes[1].Length;
                                }
                                else
                                {
                                    amountOfQuizes = 20;
                                }

                                temp = GameQuizes[1];
                                Random.Shared.Shuffle(temp);

                                Quiz[] biologyQuiz = temp.Take(amountOfQuizes).ToArray();

                                Console.WriteLine("So it Begins!");
                                for (int i = 0; i < amountOfQuizes; i++)
                                {
                                    personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizesCompleted++;
                                    Console.WriteLine(biologyQuiz[i].mainQuiz.MainQuestion);
                                    if (biologyQuiz[i].mainQuiz.StrictAnswer)
                                    {
                                        Console.WriteLine("(Have to choose all correct answers)");
                                    }
                                    else
                                    {
                                        Console.WriteLine("(only one correct is needed)");
                                    }

                                    string[] shuffledAnswers = biologyQuiz[i].mainQuiz.Answers;
                                    Random.Shared.Shuffle(shuffledAnswers);

                                    for (int j = 0; j < biologyQuiz[i].mainQuiz.Answers.Length; j++)
                                    {
                                        if ((j + 1) % 2 == 0)
                                        {
                                            Console.Write("\t");
                                        }
                                        else
                                        {
                                            Console.Write("\n");
                                        }
                                        Console.Write($"{j + 1}.{(shuffledAnswers[j]),-20}");
                                    }
                                    Console.WriteLine();
                                    Console.WriteLine("Choose answer | answers:");
                                    if (biologyQuiz[i].mainQuiz.StrictAnswer)
                                    {
                                        int[] chosenAnswers = new int[biologyQuiz[i].mainQuiz.TrueAnswers.Length];
                                        int correctAnwers = 0;
                                        for (int j = 0; j < biologyQuiz[i].mainQuiz.TrueAnswers.Length; j++)
                                        {
                                            chosenAnswers[j] = int.Parse(Console.ReadLine());
                                            for (int k = 0; k < biologyQuiz[i].mainQuiz.TrueAnswers.Length; k++)
                                            {
                                                if (biologyQuiz[i].mainQuiz.Answers[chosenAnswers[j] - 1] == biologyQuiz[i].mainQuiz.TrueAnswers[k])
                                                {
                                                    correctAnwers++;
                                                    break;
                                                }
                                            }
                                        }
                                        if (correctAnwers == biologyQuiz[i].mainQuiz.TrueAnswers.Length)
                                        {
                                            personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers++;
                                            personalStats.OverallAnsers++;
                                            Console.WriteLine("All chosen answers are correct (+)");
                                            Console.Write("Answers:");
                                            for (int j = 0; j < biologyQuiz[i].mainQuiz.TrueAnswers.Length; j++)
                                            {
                                                Console.Write(biologyQuiz[i].mainQuiz.TrueAnswers[j] + ";");
                                            }
                                            Console.WriteLine();
                                        }
                                        else
                                        {
                                            Console.WriteLine("All chosen answers are incorrect (-)");
                                        }

                                    }
                                    else
                                    {
                                        int chosenAnswer = int.Parse(Console.ReadLine());
                                        bool correctAnswer = false;
                                        for (int k = 0; k < biologyQuiz[i].mainQuiz.TrueAnswers.Length; k++)
                                        {
                                            if (biologyQuiz[i].mainQuiz.Answers[chosenAnswer - 1] == biologyQuiz[i].mainQuiz.TrueAnswers[k])
                                            {
                                                correctAnswer = true;
                                                personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers++;
                                                personalStats.OverallAnsers++;
                                                Console.WriteLine("The answer is correct (+)\n");
                                                Console.Write("Answer(s):");
                                                for (int j = 0; j < biologyQuiz[i].mainQuiz.TrueAnswers.Length; j++)
                                                {
                                                    Console.Write(biologyQuiz[i].mainQuiz.TrueAnswers[j] + ",");
                                                }
                                                Console.WriteLine();
                                                break;
                                            }
                                        }
                                        if (!correctAnswer)
                                        {
                                            Console.WriteLine("The answer is incorrect (-)");
                                        }

                                    }

                                    Console.WriteLine("\n---");
                                }
                                Console.WriteLine("Quiz is finished");
                                Console.WriteLine($"Stats: total quizes - {personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizesCompleted}, total correct answers - {personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers}");
                                personalStats.CyclePreviousStats();
                                personalStats.SaveToServer();
                                break;
                            case 3:
                                personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizType = "Biology";

                                amountOfQuizes = 0;
                                if (GameQuizes[2].Length <= 20)
                                {
                                    amountOfQuizes = GameQuizes[2].Length;
                                }
                                else
                                {
                                    amountOfQuizes = 20;
                                }

                                temp = GameQuizes[2];
                                Random.Shared.Shuffle(temp);

                                Quiz[] historyQuiz = temp.Take(amountOfQuizes).ToArray();

                                Console.WriteLine("So it Begins!");
                                for (int i = 0; i < amountOfQuizes; i++)
                                {
                                    personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizesCompleted++;
                                    Console.WriteLine(historyQuiz[i].mainQuiz.MainQuestion);
                                    if (historyQuiz[i].mainQuiz.StrictAnswer)
                                    {
                                        Console.WriteLine("(Have to choose all correct answers)");
                                    }
                                    else
                                    {
                                        Console.WriteLine("(only one correct is needed)");
                                    }

                                    string[] shuffledAnswers = historyQuiz[i].mainQuiz.Answers;
                                    Random.Shared.Shuffle(shuffledAnswers);

                                    for (int j = 0; j < historyQuiz[i].mainQuiz.Answers.Length; j++)
                                    {
                                        if ((j + 1) % 2 == 0)
                                        {
                                            Console.Write("\t");
                                        }
                                        else
                                        {
                                            Console.Write("\n");
                                        }
                                        Console.Write($"{j + 1}.{(shuffledAnswers[j]),-20}");
                                    }
                                    Console.WriteLine();
                                    Console.WriteLine("Choose answer | answers:");
                                    if (historyQuiz[i].mainQuiz.StrictAnswer)
                                    {
                                        int[] chosenAnswers = new int[historyQuiz[i].mainQuiz.TrueAnswers.Length];
                                        int correctAnwers = 0;
                                        for (int j = 0; j < historyQuiz[i].mainQuiz.TrueAnswers.Length; j++)
                                        {
                                            chosenAnswers[j] = int.Parse(Console.ReadLine());
                                            for (int k = 0; k < historyQuiz[i].mainQuiz.TrueAnswers.Length; k++)
                                            {
                                                if (historyQuiz[i].mainQuiz.Answers[chosenAnswers[j] - 1] == historyQuiz[i].mainQuiz.TrueAnswers[k])
                                                {
                                                    correctAnwers++;
                                                    break;
                                                }
                                            }
                                        }
                                        if (correctAnwers == historyQuiz[i].mainQuiz.TrueAnswers.Length)
                                        {
                                            personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers++;
                                            personalStats.OverallAnsers++;
                                            Console.WriteLine("All chosen answers are correct (+)");
                                            Console.Write("Answers:");
                                            for (int j = 0; j < historyQuiz[i].mainQuiz.TrueAnswers.Length; j++)
                                            {
                                                Console.Write(historyQuiz[i].mainQuiz.TrueAnswers[j] + ";");
                                            }
                                            Console.WriteLine();
                                        }
                                        else
                                        {
                                            Console.WriteLine("All chosen answers are incorrect (-)");
                                        }

                                    }
                                    else
                                    {
                                        int chosenAnswer = int.Parse(Console.ReadLine());
                                        bool correctAnswer = false;
                                        for (int k = 0; k < historyQuiz[i].mainQuiz.TrueAnswers.Length; k++)
                                        {
                                            if (historyQuiz[i].mainQuiz.Answers[chosenAnswer - 1] == historyQuiz[i].mainQuiz.TrueAnswers[k])
                                            {
                                                correctAnswer = true;
                                                personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers++;
                                                personalStats.OverallAnsers++;
                                                Console.WriteLine("The answer is correct (+)\n");
                                                Console.Write("Answer(s):");
                                                for (int j = 0; j < historyQuiz[i].mainQuiz.TrueAnswers.Length; j++)
                                                {
                                                    Console.Write(historyQuiz[i].mainQuiz.TrueAnswers[j] + ",");
                                                }
                                                Console.WriteLine();
                                                break;
                                            }
                                        }
                                        if (!correctAnswer)
                                        {
                                            Console.WriteLine("The answer is incorrect (-)\n");
                                        }

                                    }

                                    Console.WriteLine("\n---");
                                }
                                Console.WriteLine("Quiz is finished");
                                Console.WriteLine($"Stats: total quizes - {personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].QuizesCompleted}, total correct answers - {personalStats.PreviousStats[personalStats.PreviousStats.Length - 1].CorrectAnswers}");
                                personalStats.CyclePreviousStats();
                                personalStats.SaveToServer();
                                break;
                        }
                        break;
                    case 2:
                        foreach (var item in personalStats.PreviousStats)
                        {
                            if (item.QuizType == "NaN")
                            {
                                break;
                            }
                            Console.WriteLine(item);
                        }
                        break;
                    case 3:
                        Server leaderBoard = new Server().OpenToQuizStatsStorage();
                        leaderBoard.XMLserializer = new XmlSerializer(typeof(QuizStats[]));
                        QuizStats[] tempStats = (QuizStats[])leaderBoard.XMLserializer.Deserialize(leaderBoard.server);
                        leaderBoard.server.Close();
                        if (tempStats.Length <= 20)
                        {
                            var leaderBoardList = tempStats.OrderBy(x => x.OverallAnsers).Take(tempStats.Length).ToArray();
                            for (int i = 0; i < tempStats.Length; i++)
                            {
                                Console.WriteLine($"#{i + 1}: {leaderBoardList[i].LoginIdentifier} - {leaderBoardList[i].OverallAnsers}");
                            }
                        }
                        else
                        {
                            var leaderBoardList = tempStats.OrderBy(x => x.OverallAnsers).Take(20).ToArray();
                            for (int i = 0; i < 20; i++)
                            {
                                Console.WriteLine($"#{i + 1}: {leaderBoardList[i].LoginIdentifier} - {leaderBoardList[i].OverallAnsers}");
                            }
                        }

                        break;
                    case 4:
                        user.ChangeSettings();
                        user.SaveToServer(user);
                        break;
                    case 5:
                        Console.WriteLine("Select the topic to add question to:");
                        Console.WriteLine("Geography - 1, History - 2, Biology - 3");

                        Quiz[][] ModifiableQuizes;

                        string mainQuestion;

                        string[] trueAnswers = null;
                        int amountTrueAnswers = 0;

                        string[] answers = null;
                        int amountAnswers = 0;

                        bool strictAnswers;

                        chosenTopic = int.Parse(Console.ReadLine());
                        quizServer = new Server().OpenToQuizStorage();
                        quizServer.JSONFormatter = new DataContractJsonSerializer(typeof(Quiz[][]));
                        ModifiableQuizes = (Quiz[][])quizServer.JSONFormatter.ReadObject(quizServer.server);
                        quizServer.server.Close();
                        switch (chosenTopic)
                        {
                            case 1:
                                Console.WriteLine("Enter the main question:");
                                mainQuestion = Console.ReadLine();
                                Console.WriteLine("amount of true answers:");
                                amountTrueAnswers = int.Parse(Console.ReadLine());
                                Console.WriteLine("amount of answers:");
                                while (amountAnswers <= amountTrueAnswers)
                                {
                                    amountAnswers = int.Parse(Console.ReadLine());
                                }
                                trueAnswers = new string[amountTrueAnswers];
                                answers = new string[amountAnswers];

                                Console.WriteLine("Enter the true answers:");
                                for (int i = 0; i < amountTrueAnswers; i++)
                                {
                                    trueAnswers[i] = Console.ReadLine();
                                    answers[i] = trueAnswers[i];
                                }
                                Console.WriteLine("Enter the answers:");
                                for (int i = amountTrueAnswers; i < amountAnswers; i++)
                                {
                                    answers[i] = Console.ReadLine();
                                }

                                Console.WriteLine("is strict with answers (false - no, true - yeah):");
                                strictAnswers = bool.Parse(Console.ReadLine());

                                if (ModifiableQuizes[0][0] == null)
                                {
                                    ModifiableQuizes[0] = new Quiz[1];
                                    ModifiableQuizes[0][0] = new Quiz(new QuizStructure(mainQuestion, strictAnswers, trueAnswers, answers));
                                }
                                else
                                {
                                    temp = ModifiableQuizes[0];
                                    ModifiableQuizes[0] = new Quiz[temp.Length + 1];
                                    for (int i = 0; i < temp.Length + 1; i++)
                                    {
                                        if (i == temp.Length)
                                        {
                                            ModifiableQuizes[0][i] = new Quiz(new QuizStructure(mainQuestion, strictAnswers, trueAnswers, answers));
                                            continue;
                                        }
                                        ModifiableQuizes[0][i] = temp[i];
                                    }
                                }

                                quizServer = new Server().CreateQuizStorage();
                                quizServer.JSONFormatter = new DataContractJsonSerializer(typeof(Quiz[][]));
                                quizServer.JSONFormatter.WriteObject(quizServer.server,ModifiableQuizes);
                                quizServer.server.Close();

                                break;
                            case 2:
                                Console.WriteLine("Enter the main question:");
                                mainQuestion = Console.ReadLine();
                                Console.WriteLine("amount of true answers:");
                                amountTrueAnswers = int.Parse(Console.ReadLine());
                                Console.WriteLine("amount of answers:");
                                while (amountAnswers <= amountTrueAnswers)
                                {
                                    amountAnswers = int.Parse(Console.ReadLine());
                                }
                                trueAnswers = new string[amountTrueAnswers];
                                answers = new string[amountAnswers];

                                Console.WriteLine("Enter the true answers:");
                                for (int i = 0; i < amountTrueAnswers; i++)
                                {
                                    trueAnswers[i] = Console.ReadLine();
                                    answers[i] = trueAnswers[i];
                                }
                                Console.WriteLine("Enter the answers:");
                                for (int i = amountTrueAnswers; i < amountAnswers; i++)
                                {
                                    answers[i] = Console.ReadLine();
                                }

                                Console.WriteLine("is strict with answers (false - no, true - yeah):");
                                strictAnswers = bool.Parse(Console.ReadLine());

                                if (ModifiableQuizes[1][0] == null)
                                {
                                    ModifiableQuizes[1] = new Quiz[1];
                                    ModifiableQuizes[1][0] = new Quiz(new QuizStructure(mainQuestion, strictAnswers, trueAnswers, answers));
                                }
                                else
                                {
                                    temp = ModifiableQuizes[1];
                                    ModifiableQuizes[1] = new Quiz[temp.Length + 1];
                                    for (int i = 0; i < temp.Length + 1; i++)
                                    {
                                        if (i == temp.Length)
                                        {
                                            ModifiableQuizes[1][i] = new Quiz(new QuizStructure(mainQuestion, strictAnswers, trueAnswers, answers));
                                            continue;
                                        }
                                        ModifiableQuizes[1][i] = temp[i];
                                    }
                                }

                                quizServer = new Server().CreateQuizStorage();
                                quizServer.JSONFormatter = new DataContractJsonSerializer(typeof(Quiz[][]));
                                quizServer.JSONFormatter.WriteObject(quizServer.server, ModifiableQuizes);
                                quizServer.server.Close();
                                break;
                            case 3:
                                Console.WriteLine("Enter the main question:");
                                mainQuestion = Console.ReadLine();
                                Console.WriteLine("amount of true answers:");
                                amountTrueAnswers = int.Parse(Console.ReadLine());
                                Console.WriteLine("amount of answers:");
                                while (amountAnswers <= amountTrueAnswers)
                                {
                                    amountAnswers = int.Parse(Console.ReadLine());
                                }
                                trueAnswers = new string[amountTrueAnswers];
                                answers = new string[amountAnswers];

                                Console.WriteLine("Enter the true answers:");
                                for (int i = 0; i < amountTrueAnswers; i++)
                                {
                                    trueAnswers[i] = Console.ReadLine();
                                    answers[i] = trueAnswers[i];
                                }
                                Console.WriteLine("Enter the answers:");
                                for (int i = amountTrueAnswers; i < amountAnswers; i++)
                                {
                                    answers[i] = Console.ReadLine();
                                }

                                Console.WriteLine("is strict with answers (false - no, true - yeah):");
                                strictAnswers = bool.Parse(Console.ReadLine());

                                if (ModifiableQuizes[2][0] == null)
                                {
                                    ModifiableQuizes[2] = new Quiz[1];
                                    ModifiableQuizes[2][0] = new Quiz(new QuizStructure(mainQuestion, strictAnswers, trueAnswers, answers));
                                }
                                else
                                {
                                    temp = ModifiableQuizes[2];
                                    ModifiableQuizes[2] = new Quiz[temp.Length + 1];
                                    for (int i = 0; i < temp.Length + 1; i++)
                                    {
                                        if (i == temp.Length)
                                        {
                                            ModifiableQuizes[1][i] = new Quiz(new QuizStructure(mainQuestion, strictAnswers, trueAnswers, answers));
                                            continue;
                                        }
                                        ModifiableQuizes[2][i] = temp[i];
                                    }
                                }

                                quizServer = new Server().CreateQuizStorage();
                                quizServer.JSONFormatter = new DataContractJsonSerializer(typeof(Quiz[][]));
                                quizServer.JSONFormatter.WriteObject(quizServer.server, ModifiableQuizes);
                                quizServer.server.Close();
                                break;
                        }
                        break;
                }
            }
        }
    }



    class Server
    {
        public FileStream? server = null;
        public XmlSerializer? XMLserializer = null;
        public DataContractJsonSerializer JSONFormatter = null;

        public Server CreateLoginStorage()
        {
            server = new FileStream("C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\LoginStorage.xml", FileMode.Create);
            return this;
        }
        public Server OpenToLoginStorage()
        {
            server = new FileStream("C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\LoginStorage.xml", FileMode.Open);
            return this;
        }

        public string returnLoginStorageServerPath()
        {
            return "C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\LoginStorage.xml";
        }

        public Server CreateQuizStatsStorage()
        {
            server = new FileStream("C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\QuizStatsStorage.xml", FileMode.Create);
            return this;
        }

        public Server OpenToQuizStatsStorage()
        {
            server = new FileStream("C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\QuizStatsStorage.xml", FileMode.Open);
            return this;
        }

        public string returnQuizStatsStorageServerPath()
        {
            return "C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\QuizStatsStorage.xml";
        }

        public Server CreateQuizStorage()
        {
            server = new FileStream("C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\QuizStorage.json", FileMode.Create);
            return this;
        }

        public Server OpenToQuizStorage()
        {
            server = new FileStream("C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\QuizStorage.json", FileMode.Open);
            return this;
        }

        public string returnQuizStorageServerPath()
        {
            return "C:\\Users\\User\\source\\repos\\ConsoleApp1\\ConsoleApp1\\ProgramServer\\QuizStorage.json";
        }
    }

    [Serializable]
    public struct SeperateQuizStat
    {
        public string? QuizType { get; set; }
        public int QuizesCompleted { get; set; }
        public int CorrectAnswers { get; set; }

        public SeperateQuizStat() : this(null, 0, 0) {}
        public SeperateQuizStat(string quizType, int quizesCompleted, int corectAnswers)
        {
            QuizType = quizType;
            QuizesCompleted = quizesCompleted;
            CorrectAnswers = corectAnswers;
        }

        public override string ToString()
        {
            return $"Topic: {QuizType}, completion/right answers: {QuizesCompleted}/{CorrectAnswers}";
        }

    }

    [Serializable]
    public class QuizStats
    {
        public string? LoginIdentifier { get; set; }
        public SeperateQuizStat[] PreviousStats { get; set; }
        public int OverallAnsers { get; set; }

        public QuizStats() : this(null, null, 0) {}
        public QuizStats(string login, SeperateQuizStat[] stats, int overallAnswers)
        {
            LoginIdentifier = login;
            PreviousStats = stats;
            OverallAnsers = overallAnswers;
        }

        public void CyclePreviousStats()
        {
            SeperateQuizStat[] temp = new SeperateQuizStat[this.PreviousStats.Length + 1];
            for (int i = 0; i < this.PreviousStats.Length; i++)
            {
                temp[i] = PreviousStats[i];
            }
            temp[temp.Length - 1] = new SeperateQuizStat("NaN", 0, 0);
            PreviousStats = temp;
        }

        public void SaveToServer()
        {
            Server statsServer = new Server().OpenToQuizStatsStorage();
            statsServer.XMLserializer = new XmlSerializer(typeof(QuizStats[]));
            QuizStats[] UserStatList = (QuizStats[])statsServer.XMLserializer.Deserialize(statsServer.server);
            statsServer.server.Close();
            QuizStats[] tempList;
            bool replacing = false;
            if (UserStatList.Length == 0)
            {
                tempList = new QuizStats[1] { this };
            }
            else
            {
                foreach(var item in UserStatList)
                {
                    if (item.LoginIdentifier == this.LoginIdentifier);
                        replacing = true;
                }
                switch(replacing)
                {
                    case true:
                        tempList = UserStatList;
                        for (int i = 0; i < UserStatList.Length; i++)
                        {
                            if (tempList[i].LoginIdentifier == this.LoginIdentifier)
                            {
                                tempList[i] = this;
                                continue;
                            }
                            tempList[i] = UserStatList[i];
                        }
                        break;
                    case false:
                        tempList = new QuizStats[UserStatList.Length + 1];
                        for (int i = 0; i < UserStatList.Length + 1; i++)
                        {
                            if (i == UserStatList.Length)
                            {
                                tempList[i] = this;
                                continue;
                            }
                            tempList[i] = UserStatList[i];
                        }
                        break;
                }
            }

            statsServer = new Server().CreateQuizStatsStorage();
            statsServer.XMLserializer = new XmlSerializer(typeof(QuizStats[]));
            statsServer.XMLserializer.Serialize(statsServer.server, tempList);
            statsServer.server.Close();
        }
    }

    [DataContract]
    public struct QuizStructure
    {
        [DataMember]
        public string MainQuestion { get; set; }
        [DataMember]
        public bool StrictAnswer { get; set; }
        [DataMember]
        public string[] TrueAnswers { get; set; }
        [DataMember]
        public string[] Answers { get; set; }

        public QuizStructure(string mainQuestion, bool isStrict, string[] trueAnswers, string[] answers)
        {
            MainQuestion = mainQuestion;
            StrictAnswer = isStrict;
            TrueAnswers = trueAnswers;
            Answers = answers;
        }
    }

    [DataContract]
    public class Quiz
    {
        [DataMember]
        public QuizStructure mainQuiz;

        public Quiz(QuizStructure quiz)
        {
            mainQuiz = quiz;
        }
    }

    [Serializable]
    public struct Date
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public Date(int day, int month, int year)
        {

            Day = day;
            Month = month;
            Year = year;
        }
    }

    [Serializable]
    public class User
    {
        public string Login { get; set; }
        public string PassWord { get; set; }
        public Date DateOfBirth { get; set; }

        public User() : this(null, null, new Date(0,0,0)) {}
        public User(string login, string passWord, Date dateOfBirth)
        {
            Login = login;
            PassWord = passWord;
            DateOfBirth = dateOfBirth;
        }

        public User InitiateUserCreation()
        {
            Console.WriteLine("LOG IN (1), SIGN IN (2)");
            int userCreationPhase = int.Parse(Console.ReadLine());
            while (userCreationPhase != 0)
            {
                string? login = null;
                string? passWord = null;
                User tempUser = null;
                switch (userCreationPhase)
                {
                    case 1:
                        Console.WriteLine("LOGGING IN...");
                        if (IsStorageEmpty())
                        {
                            Console.WriteLine("Storage is empty");
                            userCreationPhase = 2;
                            continue;
                        }
                        int loggingAction = 1;
                        while (loggingAction == 1)
                        {
                            Console.WriteLine("Enter Login:");
                            login = Console.ReadLine();
                            Console.WriteLine("Enter PassWord:");
                            passWord = Console.ReadLine();

                            tempUser = LoginCheck(login, passWord);

                            if (tempUser != null)
                            {
                                Console.WriteLine("Correct info");
                                return tempUser;
                            }
                            else
                            {
                                Console.WriteLine("Wrong Login or password, try again, type 0 if you want to SING IN instead");
                                loggingAction = int.Parse(Console.ReadLine());
                                if (loggingAction == 0)
                                {
                                    userCreationPhase = 2;
                                }
                                continue;
                            }
                        }
                        userCreationPhase = 0;
                        break;
                    case 2:
                        Console.WriteLine("SINGING IN...");

                        int signingAction = 1;
                        while (signingAction == 1)
                        {
                            Console.WriteLine("Enter Login:");
                            login = Console.ReadLine();
                            Console.WriteLine("Enter PassWord:");
                            passWord = Console.ReadLine();

                            tempUser = LoginCheck(login, passWord);

                            if (tempUser != null)
                            {
                                Console.WriteLine("Login is taken");
                                continue;
                            }
                            else
                            {
                                Console.WriteLine("Enter Date of Birth:");
                                int day = int.Parse(Console.ReadLine());
                                int month = int.Parse(Console.ReadLine());
                                int year = int.Parse(Console.ReadLine());
                                tempUser = new User(login, passWord, new Date(day, month, year));
                                SaveToServer(tempUser);
                                return tempUser;
                            }
                        }

                        userCreationPhase = 0;
                        break;
                }
            }

            User user = new User("mil", "nil", new Date(0, 0, 0));
            return user;
        }

        User LoginCheck(string login, string passWord)
        {
            Server checkedServer = new Server().OpenToLoginStorage();
            checkedServer.XMLserializer = new XmlSerializer(typeof(User[]));
            User[] list = (User[])checkedServer.XMLserializer.Deserialize(checkedServer.server);
            checkedServer.server.Close();

            if (list.Length == null)
            {
                return null;
            }

            foreach (var item in list)
            {
                if (item.Login.Equals(login) && item.PassWord.Equals(passWord))
                {
                    return item;
                }
            }

            return null;
        }

        public QuizStats LogStats()
        {
            Server statsServer = new Server().OpenToQuizStatsStorage();
            statsServer.XMLserializer = new XmlSerializer(typeof(QuizStats[]));
            QuizStats[] UserStatList = (QuizStats[])statsServer.XMLserializer.Deserialize(statsServer.server);
            statsServer.server.Close();
            if (UserStatList.Length == 0)
            {
                return new QuizStats(this.Login, new SeperateQuizStat[1] { new SeperateQuizStat("NaN", 0, 0) }, 0);
            }
            else
            {
                foreach (var item in UserStatList)
                {
                    if (item.LoginIdentifier.Equals(this.Login))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        bool IsStorageEmpty()
        {
            Server checkedServer = new Server().OpenToLoginStorage();
            checkedServer.XMLserializer = new XmlSerializer(typeof(User[]));
            User[] list = (User[])checkedServer.XMLserializer.Deserialize(checkedServer.server);
            checkedServer.server.Close();
            if (list.Length == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void SaveToServer(User user)
        {
            Server serverSavedTo = new Server().OpenToLoginStorage();
            serverSavedTo.XMLserializer = new XmlSerializer(typeof(User[]));
            User[] list = (User[])serverSavedTo.XMLserializer.Deserialize(serverSavedTo.server);
            serverSavedTo.server.Close();

            User[] tempList;
            bool swapping = false;
            if (list.Length == 0)
            {
                list = new User[1] { user };
                tempList = list;
            }
            else
            {
                for (int i = 0; i < list.Length; i++)
                {
                    if (list[i].Login == user.Login)
                    {
                        swapping = true;
                    }
                }
                if (swapping)
                {
                    tempList = new User[list.Length];
                    for (int i = 0; i < list.Length; i++)
                    {
                        if (list[i].Login == user.Login)
                        {
                            tempList[i] = user;
                            continue;
                        }
                        tempList[i] = list[i];
                    }
                }
                else
                {
                    tempList = new User[list.Length + 1];

                    for (int i = 0; i < list.Length + 1; i++)
                    {
                        if (i == list.Length)
                        {
                            tempList[i] = user;
                            continue;
                        }
                        tempList[i] = list[i];
                    }
                }
            }

            serverSavedTo = new Server().CreateLoginStorage();
            serverSavedTo.XMLserializer = new XmlSerializer(typeof(User[]));
            serverSavedTo.XMLserializer.Serialize(serverSavedTo.server, tempList);
            serverSavedTo.server.Close();
        }

        public void ChangeSettings()
        {
            Server serverSavedTo = new Server().OpenToLoginStorage();
            serverSavedTo.XMLserializer = new XmlSerializer(typeof(User[]));
            User[] list = (User[])serverSavedTo.XMLserializer.Deserialize(serverSavedTo.server);
            serverSavedTo.server.Close();

            int chosenParameter = -1;
            while (chosenParameter != 0)
            {
                Console.WriteLine("Change password - 1, change date of birth - 2, exit - 0");
                chosenParameter = int.Parse(Console.ReadLine());
                switch(chosenParameter)
                {
                    case 1:
                        Console.WriteLine("Enter new passsord:");
                        PassWord = Console.ReadLine();
                        break;
                    case 2:
                        Console.WriteLine("Enter new date of birth:");
                        int day = int.Parse(Console.ReadLine());
                        int month = int.Parse(Console.ReadLine());
                        int year = int.Parse(Console.ReadLine());
                        this.DateOfBirth = new Date(day, month, year);
                        break;
                }
            }
        }
    }
}
