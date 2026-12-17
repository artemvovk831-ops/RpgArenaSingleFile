using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RpgArenaSingleFile
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainMenuForm());
        }
    }

    // ==================== МОДЕЛІ ДАНИХ ====================

    public enum CharacterType
    {
        Warrior,
        Mage,
        Rogue,
        Goblin,
        Skeleton,
        DarkSorcerer,
        Dragon
    }

    public class Hero
    {
        public string Name { get; set; }
        public string ClassName { get; set; }
        public CharacterType Type { get; set; }
        public int Level { get; set; } = 1;
        public int Exp { get; set; } = 0;
        public int MaxHp { get; set; }
        public int Hp { get; set; }
        public int MaxMp { get; set; }
        public int Mp { get; set; }
        public int Attack { get; set; }
        public int Gold { get; set; } = 50;

        public Hero(string name, int classIndex)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Артур" : name.Trim();
            switch (classIndex)
            {
                case 0:
                    ClassName = "Воїн";
                    Type = CharacterType.Warrior;
                    MaxHp = Hp = 140;
                    MaxMp = Mp = 40;
                    Attack = 16;
                    break;
                case 1:
                    ClassName = "Маг";
                    Type = CharacterType.Mage;
                    MaxHp = Hp = 95;
                    MaxMp = Mp = 90;
                    Attack = 22;
                    break;
                default:
                    ClassName = "Розбійник";
                    Type = CharacterType.Rogue;
                    MaxHp = Hp = 115;
                    MaxMp = Mp = 60;
                    Attack = 19;
                    break;
            }
        }

        public void RestFull()
        {
            Hp = MaxHp;
            Mp = MaxMp;
        }

        public bool AddExp(int amount)
        {
            Exp += amount;
            int needed = Level * 50;
            if (Exp >= needed)
            {
                Exp -= needed;
                Level++;
                MaxHp += 20;
                MaxMp += 10;
                Attack += 4;
                RestFull();
                return true;
            }
            return false;
        }
    }

    public class Enemy
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public CharacterType Type { get; set; }
        public int Level { get; set; }
        public int MaxHp { get; set; }
        public int Hp { get; set; }
        public int Attack { get; set; }
        public int GoldReward { get; set; }
        public int ExpReward { get; set; }

        public static List<Enemy> GetAllEnemies()
        {
            return new List<Enemy>
            {
                new Enemy { Name = "Лісовий Гоблін", Title = "Розвідник (Рів. 1)", Type = CharacterType.Goblin, Level = 1, MaxHp = 80, Hp = 80, Attack = 11, GoldReward = 25, ExpReward = 30 },
                new Enemy { Name = "Скелет-Воїн", Title = "Вартовий склепу (Рів. 2)", Type = CharacterType.Skeleton, Level = 2, MaxHp = 115, Hp = 115, Attack = 15, GoldReward = 45, ExpReward = 50 },
                new Enemy { Name = "Темний Чаклун", Title = "Адепт тіні (Рів. 3)", Type = CharacterType.DarkSorcerer, Level = 3, MaxHp = 140, Hp = 140, Attack = 21, GoldReward = 75, ExpReward = 80 },
                new Enemy { Name = "Вогняний Дракон", Title = "Володар попелу (Бос)", Type = CharacterType.Dragon, Level = 5, MaxHp = 230, Hp = 230, Attack = 29, GoldReward = 150, ExpReward = 160 }
            };
        }
    }

    // ==================== МАЛЮВАННЯ ПОРТРЕТІВ ====================

    public static class PortraitDrawer
    {
        public static Bitmap DrawPortrait(CharacterType type, int size = 110)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(30, 32, 38));

                using (Pen border = new Pen(Color.FromArgb(90, 95, 110), 2))
                    g.DrawRectangle(border, 1, 1, size - 3, size - 3);

                switch (type)
                {
                    case CharacterType.Warrior:
                        g.FillPolygon(Brushes.RoyalBlue, new[] { new Point(25, 95), new Point(85, 95), new Point(72, 52), new Point(38, 52) });
                        g.FillRectangle(Brushes.LightSteelBlue, 38, 55, 34, 40);
                        g.FillEllipse(Brushes.PeachPuff, 41, 24, 28, 30);
                        g.FillPie(Brushes.Silver, 39, 18, 32, 26, 180, 180);
                        g.FillRectangle(Brushes.DimGray, 53, 28, 4, 14);
                        g.FillRectangle(Brushes.Gold, 78, 65, 14, 4);
                        g.FillRectangle(Brushes.Silver, 83, 25, 4, 40);
                        break;

                    case CharacterType.Mage:
                        g.FillPolygon(Brushes.MediumPurple, new[] { new Point(24, 98), new Point(86, 98), new Point(70, 52), new Point(40, 52) });
                        g.FillEllipse(Brushes.PeachPuff, 42, 30, 26, 26);
                        g.FillPolygon(Brushes.DarkSlateBlue, new[] { new Point(30, 34), new Point(80, 34), new Point(55, 8) });
                        g.FillRectangle(Brushes.SaddleBrown, 80, 24, 4, 72);
                        g.FillEllipse(Brushes.Cyan, 75, 16, 14, 14);
                        break;

                    case CharacterType.Rogue:
                        g.FillPolygon(Brushes.SeaGreen, new[] { new Point(26, 98), new Point(84, 98), new Point(72, 48), new Point(38, 48) });
                        g.FillEllipse(Brushes.DarkGreen, 36, 18, 38, 36);
                        g.FillEllipse(Brushes.PeachPuff, 43, 28, 24, 22);
                        g.FillEllipse(Brushes.Black, 48, 35, 4, 4);
                        g.FillEllipse(Brushes.Black, 58, 35, 4, 4);
                        g.FillPolygon(Brushes.LightGray, new[] { new Point(80, 65), new Point(86, 65), new Point(83, 42) });
                        break;

                    case CharacterType.Goblin:
                        g.FillPolygon(Brushes.YellowGreen, new[] { new Point(38, 36), new Point(16, 28), new Point(36, 46) });
                        g.FillPolygon(Brushes.YellowGreen, new[] { new Point(72, 36), new Point(94, 28), new Point(74, 46) });
                        g.FillRectangle(Brushes.SaddleBrown, 38, 60, 34, 36);
                        g.FillEllipse(Brushes.OliveDrab, 36, 24, 38, 38);
                        g.FillEllipse(Brushes.OrangeRed, 45, 38, 6, 6);
                        g.FillEllipse(Brushes.OrangeRed, 59, 38, 6, 6);
                        break;

                    case CharacterType.Skeleton:
                        g.FillRectangle(Brushes.DimGray, 40, 58, 30, 36);
                        for (int y = 62; y <= 84; y += 7)
                            g.FillRectangle(Brushes.Ivory, 42, y, 26, 3);
                        g.FillEllipse(Brushes.Ivory, 38, 20, 34, 32);
                        g.FillRectangle(Brushes.Ivory, 45, 46, 20, 10);
                        g.FillEllipse(Brushes.Black, 44, 32, 7, 8);
                        g.FillEllipse(Brushes.Black, 59, 32, 7, 8);
                        break;

                    case CharacterType.DarkSorcerer:
                        g.FillPolygon(Brushes.Indigo, new[] { new Point(22, 98), new Point(88, 98), new Point(55, 16) });
                        g.FillEllipse(Brushes.Black, 42, 30, 26, 26);
                        g.FillEllipse(Brushes.Magenta, 47, 40, 5, 5);
                        g.FillEllipse(Brushes.Magenta, 58, 40, 5, 5);
                        break;

                    case CharacterType.Dragon:
                        g.FillPolygon(Brushes.Firebrick, new[] { new Point(40, 55), new Point(10, 22), new Point(24, 72) });
                        g.FillPolygon(Brushes.Firebrick, new[] { new Point(70, 55), new Point(100, 22), new Point(86, 72) });
                        g.FillPolygon(Brushes.Orange, new[] { new Point(42, 26), new Point(34, 10), new Point(48, 22) });
                        g.FillPolygon(Brushes.Orange, new[] { new Point(68, 26), new Point(76, 10), new Point(62, 22) });
                        g.FillEllipse(Brushes.DarkRed, 36, 22, 38, 42);
                        g.FillEllipse(Brushes.Gold, 45, 36, 6, 8);
                        g.FillEllipse(Brushes.Gold, 59, 36, 6, 8);
                        break;
                }
            }
            return bmp;
        }
    }

    // ==================== ВІКНО 1: ГОЛОВНЕ МЕНЮ ====================

    public class MainMenuForm : Form
    {
        private TextBox txtHeroName;
        private ComboBox cmbHeroClass;
        private PictureBox picHero;
        private Label lblHeroStats;

        private ComboBox cmbEnemy;
        private PictureBox picEnemy;
        private Label lblEnemyStats;

        private Hero currentHero;
        private List<Enemy> enemies;

        public MainMenuForm()
        {
            Text = "RPG: Вибір героя та супротивника";
            Size = new Size(680, 470);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(24, 26, 31);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            enemies = Enemy.GetAllEnemies();
            BuildUI();

            currentHero = new Hero("Артур", 0);
            RefreshHeroDisplay();
            RefreshEnemyDisplay();
        }

        private void BuildUI()
        {
            Label lblTitle = new Label
            {
                Text = "ПІДГОТОВКА ДО БОЮ",
                Dock = DockStyle.Top,
                Height = 52,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(195, 148, 45),
                ForeColor = Color.FromArgb(20, 20, 20),
                Font = new Font("Segoe UI", 16f, FontStyle.Bold)
            };
            Controls.Add(lblTitle);

            GroupBox grpHero = new GroupBox
            {
                Text = " ГЕРОЙ ",
                Location = new Point(20, 68),
                Size = new Size(305, 285),
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };

            txtHeroName = new TextBox
            {
                Text = "Артур",
                Location = new Point(15, 32),
                Size = new Size(275, 28),
                BackColor = Color.FromArgb(36, 39, 46),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f)
            };
            txtHeroName.TextChanged += (s, e) =>
            {
                currentHero.Name = string.IsNullOrWhiteSpace(txtHeroName.Text) ? "Артур" : txtHeroName.Text.Trim();
            };

            cmbHeroClass = new ComboBox
            {
                Location = new Point(15, 68),
                Size = new Size(275, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(36, 39, 46),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f)
            };
            cmbHeroClass.Items.AddRange(new object[]
            {
                "Воїн (багато HP)",
                "Маг (потужна магія)",
                "Розбійник (збалансований)"
            });
            cmbHeroClass.SelectedIndex = 0;
            cmbHeroClass.SelectedIndexChanged += (s, e) =>
            {
                int savedGold = currentHero != null ? currentHero.Gold : 50;
                currentHero = new Hero(txtHeroName.Text, cmbHeroClass.SelectedIndex);
                currentHero.Gold = savedGold;
                RefreshHeroDisplay();
            };

            picHero = new PictureBox
            {
                Location = new Point(15, 112),
                Size = new Size(110, 110),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            lblHeroStats = new Label
            {
                Location = new Point(135, 112),
                Size = new Size(155, 150),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f)
            };

            grpHero.Controls.AddRange(new Control[] { txtHeroName, cmbHeroClass, picHero, lblHeroStats });
            Controls.Add(grpHero);

            GroupBox grpEnemy = new GroupBox
            {
                Text = " СУПРОТИВНИК ",
                Location = new Point(340, 68),
                Size = new Size(305, 285),
                ForeColor = Color.OrangeRed,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };

            cmbEnemy = new ComboBox
            {
                Location = new Point(15, 32),
                Size = new Size(275, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(36, 39, 46),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f)
            };
            foreach (var en in enemies)
                cmbEnemy.Items.Add($"{en.Name} (Рів. {en.Level})");
            cmbEnemy.SelectedIndex = 0;
            cmbEnemy.SelectedIndexChanged += (s, e) => RefreshEnemyDisplay();

            picEnemy = new PictureBox
            {
                Location = new Point(15, 112),
                Size = new Size(110, 110),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            lblEnemyStats = new Label
            {
                Location = new Point(135, 112),
                Size = new Size(155, 150),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f)
            };

            grpEnemy.Controls.AddRange(new Control[] { cmbEnemy, picEnemy, lblEnemyStats });
            Controls.Add(grpEnemy);

            Button btnRest = new Button
            {
                Text = "Відновити сили",
                Location = new Point(20, 368),
                Size = new Size(305, 48),
                BackColor = Color.FromArgb(52, 56, 66),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRest.Click += (s, e) =>
            {
                currentHero.RestFull();
                RefreshHeroDisplay();
                MessageBox.Show("Здоров'я та мана героя повністю відновлені!", "Відпочинок", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            Button btnBattle = new Button
            {
                Text = "РОЗПОЧАТИ БІЙ!",
                Location = new Point(340, 368),
                Size = new Size(305, 48),
                BackColor = Color.FromArgb(24, 145, 52),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBattle.Click += BtnBattle_Click;

            Controls.Add(btnRest);
            Controls.Add(btnBattle);
        }

        private void RefreshHeroDisplay()
        {
            picHero.Image = PortraitDrawer.DrawPortrait(currentHero.Type);
            lblHeroStats.Text =
                $"Рівень: {currentHero.Level}\n" +
                $"HP: {currentHero.Hp}/{currentHero.MaxHp}\n" +
                $"MP: {currentHero.Mp}/{currentHero.MaxMp}\n" +
                $"Атака: {currentHero.Attack}\n" +
                $"Золото: {currentHero.Gold}";
        }

        private void RefreshEnemyDisplay()
        {
            Enemy template = enemies[cmbEnemy.SelectedIndex];
            picEnemy.Image = PortraitDrawer.DrawPortrait(template.Type);
            lblEnemyStats.Text =
                $"{template.Title}\n\n" +
                $"HP: {template.MaxHp}\n" +
                $"Атака: {template.Attack}\n" +
                $"Нагорода: {template.GoldReward} зол.";
        }

        private void BtnBattle_Click(object sender, EventArgs e)
        {
            if (currentHero.Hp <= 0)
            {
                MessageBox.Show("Герой виснажений! Натисни «Відновити сили» перед боєм.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Enemy template = enemies[cmbEnemy.SelectedIndex];
            Enemy battleEnemy = new Enemy
            {
                Name = template.Name,
                Title = template.Title,
                Type = template.Type,
                Level = template.Level,
                MaxHp = template.MaxHp,
                Hp = template.MaxHp,
                Attack = template.Attack,
                GoldReward = template.GoldReward,
                ExpReward = template.ExpReward
            };

            Hide();
            using (BattleForm battle = new BattleForm(currentHero, battleEnemy))
            {
                battle.ShowDialog();
            }
            RefreshHeroDisplay();
            Show();
        }
    }

    // ==================== ВІКНО 2: АРЕНА БОЮ ====================

    public class BattleForm : Form
    {
        private readonly Hero hero;
        private readonly Enemy enemy;
        private readonly Random rng = new Random();
        private int turn = 1;
        private bool battleOver = false;

        private PictureBox picHero;
        private PictureBox picEnemy;
        private Label lblHeroInfo;
        private Label lblEnemyInfo;
        private RichTextBox txtLog;

        private Button btnAttack;
        private Button btnHeavyAttack;
        private Button btnHeal;
        private Button btnRest;
        private Button btnExit;

        public BattleForm(Hero hero, Enemy enemy)
        {
            this.hero = hero;
            this.enemy = enemy;

            Text = $"Арена бою — {hero.Name} проти {enemy.Name}";
            Size = new Size(740, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(24, 26, 31);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            BuildUI();
            AppendLog($"Бій почався! {hero.Name} ({hero.ClassName}, рів. {hero.Level}) проти {enemy.Name} (рів. {enemy.Level}).");
            AppendLog($"--- Хід {turn} ---");
            RefreshStatus();
        }

        private void BuildUI()
        {
            picHero = new PictureBox
            {
                Location = new Point(25, 20),
                Size = new Size(110, 110),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = PortraitDrawer.DrawPortrait(hero.Type)
            };

            lblHeroInfo = new Label
            {
                Location = new Point(148, 22),
                Size = new Size(210, 105),
                Font = new Font("Segoe UI", 10f)
            };

            picEnemy = new PictureBox
            {
                Location = new Point(590, 20),
                Size = new Size(110, 110),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = PortraitDrawer.DrawPortrait(enemy.Type)
            };

            lblEnemyInfo = new Label
            {
                Location = new Point(370, 22),
                Size = new Size(210, 105),
                TextAlign = ContentAlignment.TopRight,
                Font = new Font("Segoe UI", 10f)
            };

            txtLog = new RichTextBox
            {
                Location = new Point(25, 145),
                Size = new Size(675, 265),
                ReadOnly = true,
                BackColor = Color.FromArgb(16, 18, 22),
                ForeColor = Color.Gainsboro,
                Font = new Font("Consolas", 10f),
                BorderStyle = BorderStyle.FixedSingle
            };

            int btnY = 428;
            int btnW = 158;
            int gap = 14;

            btnAttack = MakeActionButton("Атака (-5 MP)", 25, btnY, btnW, Color.FromArgb(165, 52, 42));
            btnAttack.Click += (s, e) => DoPlayerAction("attack");

            btnHeavyAttack = MakeActionButton("Сильна Атака (-18 MP)", 25 + (btnW + gap), btnY, btnW, Color.FromArgb(190, 95, 25));
            btnHeavyAttack.Click += (s, e) => DoPlayerAction("heavy");

            btnHeal = MakeActionButton("Лікування (-12 MP)", 25 + (btnW + gap) * 2, btnY, btnW, Color.FromArgb(38, 138, 68));
            btnHeal.Click += (s, e) => DoPlayerAction("heal");

            btnRest = MakeActionButton("Відпочинок (+20 MP)", 25 + (btnW + gap) * 3, btnY, btnW, Color.FromArgb(46, 102, 168));
            btnRest.Click += (s, e) => DoPlayerAction("rest");

            btnExit = MakeActionButton("Повернутися в меню", 25, 476, 675, Color.FromArgb(55, 60, 70));
            btnExit.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                picHero, lblHeroInfo, picEnemy, lblEnemyInfo, txtLog,
                btnAttack, btnHeavyAttack, btnHeal, btnRest, btnExit
            });
        }

        private Button MakeActionButton(string text, int x, int y, int w, Color bg)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 38),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void AppendLog(string msg)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        private void RefreshStatus()
        {
            lblHeroInfo.Text =
                $"{hero.Name} ({hero.ClassName}, р.{hero.Level})\n" +
                $"HP: {hero.Hp} / {hero.MaxHp}\n" +
                $"MP: {hero.Mp} / {hero.MaxMp}\n" +
                $"Атака: {hero.Attack} | Золото: {hero.Gold}";

            lblEnemyInfo.Text =
                $"{enemy.Name}\n" +
                $"{enemy.Title}\n" +
                $"HP: {enemy.Hp} / {enemy.MaxHp}\n" +
                $"Атака: {enemy.Attack}";

            btnAttack.Enabled = !battleOver && hero.Mp >= 5;
            btnHeavyAttack.Enabled = !battleOver && hero.Mp >= 18;
            btnHeal.Enabled = !battleOver && hero.Mp >= 12;
            btnRest.Enabled = !battleOver;
        }

        private void DoPlayerAction(string action)
        {
            if (battleOver) return;

            if (action == "attack")
            {
                hero.Mp -= 5;
                int dmg = hero.Attack + rng.Next(-2, 4);
                enemy.Hp = Math.Max(0, enemy.Hp - dmg);
                AppendLog($"{hero.Name} виконує АТАКУ (-5 MP) і завдає {enemy.Name} {dmg} шкоди.");
            }
            else if (action == "heavy")
            {
                hero.Mp -= 18;
                int dmg = (int)(hero.Attack * 1.75) + rng.Next(0, 6);
                enemy.Hp = Math.Max(0, enemy.Hp - dmg);
                AppendLog($"{hero.Name} завдає СИЛЬНОГО УДАРУ (-18 MP) на {dmg} шкоди!");
            }
            else if (action == "heal")
            {
                hero.Mp -= 12;
                int heal = 32 + hero.Level * 5;
                int before = hero.Hp;
                hero.Hp = Math.Min(hero.MaxHp, hero.Hp + heal);
                AppendLog($"{hero.Name} використовує ЛІКУВАННЯ (-12 MP) і відновлює {hero.Hp - before} HP.");
            }
            else if (action == "rest")
            {
                int before = hero.Mp;
                hero.Mp = Math.Min(hero.MaxMp, hero.Mp + 20);
                AppendLog($"{hero.Name} переводить подих і відновлює {hero.Mp - before} MP.");
            }

            if (enemy.Hp <= 0)
            {
                battleOver = true;
                hero.Gold += enemy.GoldReward;
                bool leveledUp = hero.AddExp(enemy.ExpReward);
                AppendLog($"ПЕРЕМОГА! {enemy.Name} переможений. Отримано {enemy.GoldReward} золота та {enemy.ExpReward} досвіду!");
                if (leveledUp)
                    AppendLog($"НОВИЙ РІВЕНЬ! {hero.Name} досяг {hero.Level} рівня! Характеристики зросли.");
                RefreshStatus();
                return;
            }

            // Хід ворога
            int enemyDmg = Math.Max(1, enemy.Attack + rng.Next(-2, 4));
            hero.Hp = Math.Max(0, hero.Hp - enemyDmg);
            AppendLog($"{enemy.Name} атакує у відповідь і завдає {enemyDmg} шкоди!");

            if (hero.Hp <= 0)
            {
                battleOver = true;
                AppendLog($"ПОРАЗКА... {hero.Name} впав у бою. Поверніться в меню, щоб відновити сили.");
                RefreshStatus();
                return;
            }

            // Випадкова подія на парних ходах
            if (turn % 2 == 0)
            {
                int roll = rng.Next(3);
                if (roll == 0)
                {
                    int foundGold = rng.Next(5, 16);
                    hero.Gold += foundGold;
                    AppendLog($"[Подія] Ви знайшли на арені гаманець із {foundGold} золотими!");
                }
                else if (roll == 1)
                {
                    int bonusMp = Math.Min(hero.MaxMp - hero.Mp, 8);
                    hero.Mp += bonusMp;
                    AppendLog($"[Подія] Магічний потік відновив +{bonusMp} MP.");
                }
            }

            turn++;
            AppendLog($"--- Хід {turn} ---");
            RefreshStatus();
        }
    }
}
