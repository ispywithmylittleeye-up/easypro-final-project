using System;

namespace ConsoleApple
{
    internal class FinalProject
    {
        public static void Run()
        {
            // Характеристики босса
            int bossHp = 300;
            int bossAttack = 30;

            // Характеристики героя
            int heroHp = 300;
            int mana = 100;
            
            // Способности
            int normalAttack = 30;
            int fireBallAttack = 50;
            int fireBallMana = 50;
            int explosionAttack = 100;
            
            int healHp = 50;
            int chargeMana = 25;
            int healLimit = 3;
            int healTimes = 0;

            bool canUseExplosion = false;

            Console.WriteLine("Вы находитесь высоко в горах, в мрачной башне замка. Ветер сильно завывает в ваших ушах...");
            Console.WriteLine("...Перед вами адский дракон с огненными глазами и острыми, как мечи, когтями...");
            Console.WriteLine("...Легенды гласят, что тот, кто победит его, получит бесконечную удачу и кучу сундуков с золотом!");
            Console.WriteLine("\n--- ИНФОРМАЦИЯ ---");
            Console.WriteLine($"Босс: {bossHp} HP, {bossAttack} урона.");
            Console.WriteLine($"Герой: {heroHp} HP, {mana} маны.");
            Console.WriteLine($"Способности:");
            Console.WriteLine($"- Обычная атака: {normalAttack} урона");
            Console.WriteLine($"- Огненный шар: {fireBallAttack} урона (стоит {fireBallMana} маны)");
            Console.WriteLine($"- Взрыв: {explosionAttack} урона (доступен ТОЛЬКО после огненного шара)");
            Console.WriteLine($"- Исцеление: +{healHp} HP и +{chargeMana} маны (всего {healLimit} раза)");
            Console.WriteLine("------------------\n");

            while (bossHp > 0 && heroHp > 0)
            {
                Console.WriteLine($"\nВаше HP: {heroHp} | Мана: {mana} | Босс HP: {bossHp} | Хилок осталось: {healLimit - healTimes}");
                Console.WriteLine("Выберите способность:");
                Console.WriteLine("1. Обычная атака");
                Console.WriteLine("2. Огненный шар");
                Console.WriteLine("3. Взрыв");
                Console.WriteLine("4. Исцеление и заряд маны");
                Console.WriteLine("5. Сдаться и выйти");

                string input = Console.ReadLine();
                bool validMove = true;

                if (input == "1")
                {
                    Console.WriteLine("Вы нанесли удар мечом!");
                    bossHp -= normalAttack;
                }
                else if (input == "2")
                {
                    if (mana >= fireBallMana)
                    {
                        Console.WriteLine("Вы выпустили огромный огненный шар!");
                        bossHp -= fireBallAttack;
                        mana -= fireBallMana;
                        canUseExplosion = true;
                    }
                    else
                    {
                        Console.WriteLine("Недостаточно маны для огненного шара!");
                        validMove = false;
                    }
                }
                else if (input == "3")
                {
                    if (canUseExplosion)
                    {
                        Console.WriteLine("БУМ! Произошел мощнейший взрыв!");
                        bossHp -= explosionAttack;
                        canUseExplosion = false;
                    }
                    else
                    {
                        Console.WriteLine("Нужно сначала подготовить взрыв огненным шаром!");
                        validMove = false;
                    }
                }
                else if (input == "4")
                {
                    if (healTimes < healLimit)
                    {
                        Console.WriteLine("Вы восстановили силы!");
                        heroHp += healHp;
                        mana += chargeMana;
                        healTimes++;
                    }
                    else
                    {
                        Console.WriteLine("Количество исцелений закончилось!");
                        validMove = false;
                    }
                }
                else if (input == "5")
                {
                    Console.WriteLine("Вы позорно сбежали с поля боя...");
                    return;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда! Попробуйте еще раз.");
                    validMove = false;
                }

                // Ответный удар босса, если он еще жив и ход был совершен
                if (validMove && bossHp > 0)
                {
                    Console.WriteLine($"Дракон атакует вас и наносит {bossAttack} урона!");
                    heroHp -= bossAttack;
                }
            }

            if (bossHp <= 0)
            {
                Console.WriteLine("\nПобеда! Дракон повержен! Вы обрели славу и богатства!");
            }
            else if (heroHp <= 0)
            {
                Console.WriteLine("\nВы пали в бою... Дракон победил, и ваше имя будет забыто.");
            }
            
            Console.WriteLine("Нажмите любую клавишу, чтобы выйти...");
            Console.ReadKey();
        }
    }
}
