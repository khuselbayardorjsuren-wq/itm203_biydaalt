
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace ByatshanMathematicch
{
    public partial class Form1 : Form
    {
        private readonly Random _random = new Random();
        private AnimalInfo _currentAnimal;
        private int _questionsAnswered = 0;
        private int _correctAnswers = 0;
        private int _questionAnswer = 1;
        private const int TotalQuestions = 5;

        private readonly AnimalInfo[] _animals =
        {
            new AnimalInfo("cat","🐱","Муур",Color.FromArgb(255,220,190)),
            new AnimalInfo("dog","🐶","Нохой",Color.FromArgb(190,220,255)),
            new AnimalInfo("rabbit","🐰","Туулай",Color.FromArgb(220,210,255)),
            new AnimalInfo("bear","🐻","Баавгай",Color.FromArgb(255,210,220)),
            new AnimalInfo("fox","🦊","Үнэг",Color.FromArgb(255,230,180))
        };

        private readonly Color purple = Color.FromArgb(105, 85, 180);
        private readonly Color darkPurple = Color.FromArgb(70, 57, 125);
        private readonly Color background = Color.FromArgb(246, 244, 255);

        public Form1()
        {
            _currentAnimal = _animals[0];
            Text = "Бяцхан математикч";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 780);
            MinimumSize = new Size(1116, 819);
            BackColor = background;
            Font = new Font("Segoe UI", 11F);
            ShowHomeScreen();
        }

        private void ShowHomeScreen()
        {
            Controls.Clear();
            BackColor = background;

            AddHeader(
                "🍎 БЯЦХАН МАТЕМАТИКЧ 🍎",
                "Тоглож байхдаа тоолж сурцгаая!"
            );

            Panel mainCard = MakePanel(
                35, 135, 1030, 570, Color.White
            );

            mainCard.Controls.Add(MakeLabel(
                "Сайн уу, бяцхан найз минь! 👋",
                20, 25, 990, 55, 25F, darkPurple, true
            ));

            mainCard.Controls.Add(MakeLabel(
                "Өөрийн амьтны профайлыг сонгоорой",
                20, 90, 990, 40, 16F, Color.Gray
            ));

            List<ScoreRecord> scores = LoadScores();

            for (int i = 0; i < _animals.Length; i++)
            {
                AnimalInfo animal = _animals[i];
                int bestScore = GetBestScore(scores, animal.Key);

                Button animalButton = MakeButton(
                    animal.Emoji + "\n\n" +
                    animal.Name + "\n" +
                    "Оноо: " + bestScore + " / 5",
                    animal.CardColor, 170, 220, 17F, darkPurple
                );

                animalButton.Location = new Point(20 + i * 200, 165);

                animalButton.Click += (sender, e) =>
                {
                    _currentAnimal = animal;
                    _questionsAnswered = 0;
                    _correctAnswers = 0;
                    ShowGameScreen();
                };

                mainCard.Controls.Add(animalButton);
            }

            mainCard.Controls.Add(MakeLabel(
                "⭐ Нийт 5 бодлого бодож, оноогоо цуглуулаарай!",
                20, 410, 990, 45, 16F, purple, true
            ));

            mainCard.Controls.Add(MakeLabel(
                "🏆 Тоглоомын явцад бусад амьтдын оноог харах боломжтой.",
                20, 460, 990, 40, 13F, Color.Gray
            ));

            Button resetButton = MakeButton(
                "🔄 БҮХ ОНООГ ШИНЭЭР ЭХЛҮҮЛЭХ",
                Color.FromArgb(255, 205, 95),
                350, 45, 13F, darkPurple
            );

            resetButton.Location = new Point(340, 510);

            resetButton.Click += (sender, e) =>
            {
                ResetAllScores();
            };

            mainCard.Controls.Add(resetButton);
            Controls.Add(mainCard);
        }

        private void ResetAllScores()
        {
            DialogResult result = MessageBox.Show(
                "Бүх амьтны хадгалсан оноог 0 болгох уу?\n\n" +
                "Энэ үйлдлийг буцаах боломжгүй.",
                "Бүх оноог шинээр эхлүүлэх",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                List<string> lines = new List<string>();

                foreach (AnimalInfo animal in _animals)
                {
                    lines.Add(animal.Key + "|0");
                }

                File.WriteAllLines(GetScoreFile(), lines);

                _questionsAnswered = 0;
                _correctAnswers = 0;

                ShowHomeScreen();

                MessageBox.Show(
                    "Бүх хүүхдийн оноог амжилттай 0 болголоо! 🎉",
                    "Амжилттай",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Оноо шинэчлэхэд алдаа гарлаа: " + ex.Message,
                    "Алдаа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ShowGameScreen(string feedback = "")
        {
            if (_questionsAnswered >= TotalQuestions)
            {
                ShowResultScreen();
                return;
            }

            _questionAnswer = _questionsAnswered + 1;

            Controls.Clear();
            BackColor = background;

            AddHeader(
                "🍎 АЛИМ ТООЛЪЁ!",
                _currentAnimal.Emoji + " " +
                _currentAnimal.Name + " -ийн адал явдал"
            );

            Panel gameCard = MakePanel(
                20, 125, 690, 590, Color.White
            );

            gameCard.Controls.Add(MakeLabel(
                "БОДЛОГО " + (_questionsAnswered + 1) + " / 5",
                15, 20, 660, 40, 16F, purple, true
            ));

            gameCard.Controls.Add(MakeLabel(
                "ХЭДЭН АЛИМ БАЙНА ВЭ?",
                15, 70, 660, 45, 22F, darkPurple, true
            ));

            string apples = "";

            for (int i = 0; i < _questionAnswer; i++)
                apples += "🍎  ";

            gameCard.Controls.Add(MakeLabel(
                apples, 15, 125, 660, 110,
                43F, Color.FromArgb(220, 85, 80), true
            ));

            gameCard.Controls.Add(MakeLabel(
                "Алимыг нэг нэгээр нь тоолоорой!",
                15, 240, 660, 35, 14F, Color.Gray
            ));

            gameCard.Controls.Add(MakeLabel(
                "ЗӨВ ХАРИУЛТАА СОНГООРОЙ 👇",
                15, 290, 660, 35, 15F, darkPurple, true
            ));

            Color[] colors =
            {
                Color.FromArgb(255,150,150),
                Color.FromArgb(120,195,150),
                Color.FromArgb(115,165,225),
                Color.FromArgb(175,145,220),
                Color.FromArgb(245,185,105)
            };

            for (int number = 1; number <= 5; number++)
            {
                int selectedAnswer = number;

                Button answerButton = MakeButton(
                    number.ToString(),
                    colors[number - 1], 112, 85, 29F, Color.White
                );

                answerButton.Location = new Point(
                    20 + (number - 1) * 130, 345
                );

                answerButton.Click += (sender, e) =>
                {
                    CheckAnswer(selectedAnswer);
                };

                gameCard.Controls.Add(answerButton);
            }

            gameCard.Controls.Add(MakeLabel(
                feedback, 15, 445, 660, 45, 13F,
                Color.FromArgb(40, 150, 100), true
            ));

            gameCard.Controls.Add(MakeLabel(
                "✅ ЗӨВ ХАРИУЛТ: " + _correctAnswers + " / 5",
                15, 493, 660, 40, 16F, darkPurple, true
            ));

            Button homeButton = MakeButton(
                "🏠 НҮҮР ХУУДАС",
                Color.FromArgb(225, 225, 245),
                160, 38, 11F, darkPurple
            );

            homeButton.Location = new Point(20, 540);
            homeButton.Click += (sender, e) => ShowHomeScreen();
            gameCard.Controls.Add(homeButton);

            Button restartButton = MakeButton(
                "🔄 ШИНЭЭР ЭХЛҮҮЛЭХ",
                Color.FromArgb(255, 205, 95),
                230, 38, 12F, darkPurple
            );

            restartButton.Location = new Point(205, 540);
            restartButton.Click += (sender, e) => RestartGame();
            gameCard.Controls.Add(restartButton);

            Controls.Add(gameCard);

            AddRankingPanel(true);
        }

        private void RestartGame()
        {
            _questionsAnswered = 0;
            _correctAnswers = 0;
            ShowGameScreen("🔄 Шинэ тоглолт эхэллээ!");
        }

        private void CheckAnswer(int selectedAnswer)
        {
            if (_questionsAnswered >= TotalQuestions)
                return;

            string message;

            if (selectedAnswer == _questionAnswer)
            {
                _correctAnswers++;
                message = "🎉 Маш сайн! Зөв хариуллаа!";
            }
            else
            {
                message = "😊 Зүгээр ээ! Дараагийн тоог үзье!";
            }

            _questionsAnswered++;

            if (_questionsAnswered >= TotalQuestions)
            {
                SaveBestScore();
                ShowResultScreen();
            }
            else
            {
                ShowGameScreen(message);
            }
        }

        private void ShowResultScreen()
        {
            Controls.Clear();
            BackColor = background;

            AddHeader(
                "🏆 ТОГЛООМ ДУУСЛАА!",
                _currentAnimal.Emoji + " " + _currentAnimal.Name
            );

            Panel resultCard = MakePanel(
                20, 125, 690, 590, Color.White
            );

            resultCard.Controls.Add(MakeLabel(
                "ЧИ МАШ САЙН ОРОЛДЛОО! 🎉",
                15, 45, 660, 55, 23F, darkPurple, true
            ));

            resultCard.Controls.Add(MakeLabel(
                "Таны авсан оноо",
                15, 120, 660, 40, 17F, Color.Gray
            ));

            resultCard.Controls.Add(MakeLabel(
                _correctAnswers + " / 5",
                15, 170, 660, 100, 55F,
                _correctAnswers >= 4
                    ? Color.FromArgb(65, 175, 85)
                    : Color.FromArgb(230, 145, 55),
                true
            ));

            string resultMessage =
                _correctAnswers == 5
                ? "🌟 ГАЙХАЛТАЙ! БҮГДИЙГ ЗӨВ БОДЛОО!"
                : _correctAnswers == 4
                    ? "👏 МАШ САЙН! АМЖИЛТТАЙ!"
                    : "😊 ДАХИН ОРОЛДООД ҮЗЭЭРЭЙ!";

            resultCard.Controls.Add(MakeLabel(
                resultMessage, 20, 280, 650, 60,
                15F, darkPurple, true
            ));

            resultCard.Controls.Add(MakeLabel(
                "Зөв хариулт бүр 1 оноо.",
                20, 350, 650, 35, 14F, Color.Gray
            ));

            Button againButton = MakeButton(
                "🔄 ДАХИН ТОГЛОХ",
                Color.FromArgb(75, 175, 220),
                250, 60, 16F, Color.White
            );

            againButton.Location = new Point(35, 430);
            againButton.Click += (sender, e) => RestartGame();
            resultCard.Controls.Add(againButton);

            Button homeButton = MakeButton(
                "🏠 НҮҮР ХУУДАС",
                Color.FromArgb(100, 190, 155),
                250, 60, 16F, Color.White
            );

            homeButton.Location = new Point(395, 430);
            homeButton.Click += (sender, e) => ShowHomeScreen();
            resultCard.Controls.Add(homeButton);

            Controls.Add(resultCard);

            AddRankingPanel(false);
        }

        private void AddRankingPanel(bool showCurrentScore)
        {
            Panel rankingPanel = MakePanel(
                725, 125, 355, 590, Color.White
            );

            rankingPanel.Controls.Add(MakeLabel(
                "🏆 ХҮҮХДҮҮДИЙН ОНОО",
                10, 15, 335, 50, 17F, darkPurple, true
            ));

            List<ScoreRecord> ranking = GetRanking(showCurrentScore);

            int rank = 0;
            int previousScore = -1;

            for (int i = 0; i < ranking.Count; i++)
            {
                ScoreRecord record = ranking[i];

                if (record.Score != previousScore)
                    rank = i + 1;

                previousScore = record.Score;

                Color rowColor =
                    record.Key == _currentAnimal.Key
                    ? Color.FromArgb(239, 237, 255)
                    : Color.FromArgb(247, 247, 252);

                Panel row = MakePanel(
                    12, 75 + i * 82, 330, 68, rowColor
                );

                string medal =
                    rank == 1 ? "🥇" :
                    rank == 2 ? "🥈" :
                    rank == 3 ? "🥉" :
                    rank.ToString() + ".";

                row.Controls.Add(MakeLabel(
                    medal, 5, 5, 42, 55, 18F, darkPurple, true
                ));

                row.Controls.Add(MakeLabel(
                    record.Emoji, 45, 5, 45, 55, 23F, darkPurple
                ));

                row.Controls.Add(MakeLabel(
                    record.Name, 90, 5, 135, 55, 12F, darkPurple, true
                ));

                row.Controls.Add(MakeLabel(
                    record.Score + "/5",
                    225, 5, 95, 55, 16F,
                    record.Score >= 4
                        ? Color.FromArgb(50, 155, 85)
                        : darkPurple,
                    true
                ));

                rankingPanel.Controls.Add(row);
            }

            rankingPanel.Controls.Add(MakeLabel(
                "⭐ Амьтан бүрийн хамгийн өндөр оноо",
                10, 490, 335, 40, 11F, Color.Gray
            ));

            rankingPanel.Controls.Add(MakeLabel(
                "Нэг зөв хариулт = 1 оноо",
                10, 530, 335, 35, 11F, darkPurple, true
            ));

            Controls.Add(rankingPanel);
        }

        private List<ScoreRecord> GetRanking(bool showCurrentScore)
        {
            List<ScoreRecord> savedScores = LoadScores();
            List<ScoreRecord> ranking = new List<ScoreRecord>();

            foreach (AnimalInfo animal in _animals)
            {
                int score = GetBestScore(savedScores, animal.Key);

                if (showCurrentScore &&
                    animal.Key == _currentAnimal.Key)
                    score = Math.Max(score, _correctAnswers);

                ranking.Add(new ScoreRecord
                {
                    Key = animal.Key,
                    Name = animal.Name,
                    Emoji = animal.Emoji,
                    Score = score
                });
            }

            ranking.Sort((a, b) => b.Score.CompareTo(a.Score));
            return ranking;
        }

        private string GetScoreFile()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ByatshanMathematicch"
            );

            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "scores.txt");
        }

        private List<ScoreRecord> LoadScores()
        {
            List<ScoreRecord> records = new List<ScoreRecord>();

            try
            {
                string path = GetScoreFile();

                if (!File.Exists(path))
                    return records;

                foreach (string line in File.ReadAllLines(path))
                {
                    string[] parts = line.Split('|');

                    if (parts.Length != 2)
                        continue;

                    int score;

                    if (int.TryParse(parts[1], out score))
                    {
                        AnimalInfo animal = Array.Find(
                            _animals, a => a.Key == parts[0]
                        );

                        if (animal != null)
                        {
                            records.Add(new ScoreRecord
                            {
                                Key = animal.Key,
                                Name = animal.Name,
                                Emoji = animal.Emoji,
                                Score = Math.Max(0, Math.Min(5, score))
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Оноо уншихад алдаа гарлаа: " + ex.Message
                );
            }

            return records;
        }

        private int GetBestScore(
            List<ScoreRecord> records, string key)
        {
            ScoreRecord record = records.Find(x => x.Key == key);
            return record == null ? 0 : record.Score;
        }

        private void SaveBestScore()
        {
            try
            {
                List<ScoreRecord> records = LoadScores();

                ScoreRecord existing = records.Find(
                    x => x.Key == _currentAnimal.Key
                );

                if (existing == null)
                {
                    records.Add(new ScoreRecord
                    {
                        Key = _currentAnimal.Key,
                        Name = _currentAnimal.Name,
                        Emoji = _currentAnimal.Emoji,
                        Score = _correctAnswers
                    });
                }
                else if (_correctAnswers > existing.Score)
                {
                    existing.Score = _correctAnswers;
                }

                List<string> lines = new List<string>();

                foreach (AnimalInfo animal in _animals)
                {
                    int score = GetBestScore(records, animal.Key);
                    lines.Add(animal.Key + "|" + score);
                }

                File.WriteAllLines(GetScoreFile(), lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Оноо хадгалахад алдаа гарлаа: " + ex.Message
                );
            }
        }

        private void AddHeader(string title, string subtitle)
        {
            Panel header = new Panel();

            header.Location = new Point(0, 0);
            header.Size = new Size(1100, 110);

            header.Paint += (sender, e) =>
            {
                using (LinearGradientBrush brush =
                    new LinearGradientBrush(
                        header.ClientRectangle,
                        Color.FromArgb(130, 105, 210),
                        Color.FromArgb(75, 65, 155),
                        0F))
                {
                    e.Graphics.FillRectangle(
                        brush, header.ClientRectangle
                    );
                }
            };

            header.Controls.Add(MakeLabel(
                title, 30, 12, 1040, 48, 25F, Color.White, true
            ));

            header.Controls.Add(MakeLabel(
                subtitle, 30, 62, 1040, 30, 13F, Color.White
            ));

            Controls.Add(header);
            header.SendToBack();
        }

        private Label MakeLabel(
            string text, int x, int y, int width, int height,
            float size, Color color, bool bold = false)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                ForeColor = color,
                BackColor = Color.Transparent,
                Font = new Font(
                    "Segoe UI", size,
                    bold ? FontStyle.Bold : FontStyle.Regular
                ),
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private Panel MakePanel(
            int x, int y, int width, int height, Color color)
        {
            return new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = color,
                BorderStyle = BorderStyle.None
            };
        }

        private Button MakeButton(
            string text, Color color, int width, int height,
            float size, Color textColor)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(width, height),
                BackColor = color,
                ForeColor = textColor,
                Font = new Font("Segoe UI", size, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(color, 0.12F);

            return button;
        }

        private sealed class AnimalInfo
        {
            public string Key { get; }
            public string Emoji { get; }
            public string Name { get; }
            public Color CardColor { get; }

            public AnimalInfo(string key, string emoji, string name, Color cardColor)
            {
                Key = key;
                Emoji = emoji;
                Name = name;
                CardColor = cardColor;
            }
        }

        private sealed class ScoreRecord
        {
            public string Key { get; set; }
            public string Name { get; set; }
            public string Emoji { get; set; }
            public int Score { get; set; }
        }
    }
}
