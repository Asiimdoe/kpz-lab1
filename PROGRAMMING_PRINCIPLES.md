# Принципи програмування

Принципи, яких я намагався дотримуватись у цій роботі (взяв свою стару ЛР3 з .NET).

## 1. SRP (Single Responsibility Principle)
Вся логіка лежить окремо в бібліотеці [ClassLibrary1](ClassLibrary1/Class1.cs), а в [Lab3/Program.cs](Lab3/Program.cs#L1-L41) тільки тестування і вивід в консоль. У самій бібліотеці класи теж розбиті по задачах:
- [StringExtension](ClassLibrary1/Class1.cs#L7-L27) - розширення для рядків
- [ArrayExtension](ClassLibrary1/Class1.cs#L28-L56) - методи для масивів
- [ExtendedDictionaryElement](ClassLibrary1/Class1.cs#L57-L69) - один елемент словника (ключ + 2 значення)
- [ExtendedDictionary](ClassLibrary1/Class1.cs#L70-L137) - сама колекція

## 2. OCP (Open/Closed Principle)
Завдяки extension-методам у [StringExtension](ClassLibrary1/Class1.cs#L7-L27) та [ArrayExtension](ClassLibrary1/Class1.cs#L28-L56) можна додавати нові методи до `string` і масивів, не чіпаючи стандартні класи. А [ExtendedDictionary](ClassLibrary1/Class1.cs#L70-L137) зроблений через generics `<T, U, V>`, тому працює з будь-якими типами без правок самого класу.

## 3. DRY (Don't Repeat Yourself)
Замість того щоб писати окремі методи під `int[]`, `string[]` і `double[]`, зроблені загальні [Countt](ClassLibrary1/Class1.cs#L30-L43) і [Unique](ClassLibrary1/Class1.cs#L44-L55) (в [Program.cs](Lab3/Program.cs#L8-L16) вони якраз тестуються на трьох різних типах). Також метод [Add](ClassLibrary1/Class1.cs#L79-L83) не шукає ключ вручну, а просто викликає [ContainsKey](ClassLibrary1/Class1.cs#L97-L106).

## 4. KISS (Keep It Simple, Stupid)
Код написаний максимально прямо, без ускладнень. Наприклад, [WordCount](ClassLibrary1/Class1.cs#L9-L18) просто йде по рядку циклом `for`, а [GetEnumerator](ClassLibrary1/Class1.cs#L133-L136) напряму повертає енумератор від `List`.

## 5. YAGNI (You Aren't Gonna Need It)
У [ExtendedDictionary](ClassLibrary1/Class1.cs#L70-L137) є тільки те, що вимагалось у завданні (`Count`, `Add`, `Remove`, `ContainsKey`, `ContainsValue`, індексатор і `GetEnumerator`), нічого зайвого про запас не дописував.
