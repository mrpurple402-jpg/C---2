string[] fruits = { "apple", "banana", "orange", "lemon", "grape", "carrot", "tomato", "blackberry" };
Console.WriteLine("Добро пожаловать в игру 'Меvори'!");
Console.WriteLine("Вам нужно запомнить слова, которые появляются на экране, и потом ввести их в правильном порядке.");
Console.WriteLine("Сколько слов вы хотите запомнить? (1 - 10): ");

int NumberOfWords;

Console.Write($"Введите число от 1 до {fruits.Length}:");
while (!int.TryParse(Console.ReadLine(), out NumberOfWords) || NumberOfWords < 1 || NumberOfWords > fruits.Length)
{
    Console.WriteLine($"Ошибка! Введите корректное число от 1 до {fruits.Length}:");
}
Console.WriteLine($"Вы выбрали количество слов: {NumberOfWords}");
Random random = new Random();

for (int i = fruits.Length - 1; i > 0; i--)
{
int j = random.Next(i + 1);
string temp = fruits[i];
fruits[i] = fruits[j];
fruits[j] = temp;
}
string[] words = new string[NumberOfWords];

Array.Copy(fruits, words, NumberOfWords);

Console.WriteLine("Приготовьтесь! Слова появятся на экране через 3 секунды...");
Thread.Sleep(1000);
Console.WriteLine("Приготовьтесь! Слова появятся на экране через 2 секунды...");
Thread.Sleep(1000);
Console.WriteLine("Приготовьтесь! Слова появятся на экране через 1 секунды...");
Thread.Sleep(1000);
foreach (string word in words)
{
    Console.WriteLine(word);
    Thread.Sleep(2000);
}
Console.Clear();

Console.WriteLine("Теперь напишите слова в том порядке, в котором они были показаны.");

string[] wordsplayer = new string[NumberOfWords];

for (int i = 0; i < NumberOfWords; i++)
{
    Console.Write($"слово {i + 1}: ");
    wordsplayer[i] = Console.ReadLine();
}
int counter = 0;

for (int i = 0; i < NumberOfWords; i++)
{
    if (wordsplayer[i] == words[i])
    {
        counter++;
    }
}
Console.WriteLine($"Вы правильно вспомнили {counter} из {NumberOfWords} слов");
int scores = counter * 10;
Console.WriteLine($"Ваш счёт: {scores} очков");

if (counter == NumberOfWords)
{
    Console.WriteLine("Поздравляем! У вас хорошая память");
}
else
{
    Console.WriteLine("Неплохо, но можно лучше! Попробуйте снова.");
}