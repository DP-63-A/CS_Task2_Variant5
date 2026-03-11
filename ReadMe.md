# Education task Project example

## English
### General Recommendations
* Every project, whether created in class or independently, must function properly and be configured correctly.  
* Before submitting a project, you must ensure not only that all Unit tests are passed, but also that your code is in order.  
* This means that it must not only be free of compilation errors, but also that all warnings have been resolved.  
* Adding new warnings to the <NoWarn></NoWarn> block (or other equivalent actions) is only permitted with the instructor's approval.  
* The project settings block (*.csproj) specified below cannot be modified except in the cases described above.  
````  
<PropertyGroup>  
<OutputType>Exe</OutputType>
<TargetFramework>NET8.0</TargetFramework>
<EnableNETAnalyzers>true</EnableNETAnalyzers>
<AnalysisMode>AllEnabledByDefault</AnalysisMode>
<CodeAnalysisTreatWarningsAsErrors>false</CodeAnalysisTreatWarningsAsErrors>
<NoWarn>SA0001,SA1633</NoWarn>
</PropertyGroup>
```` 

### Configuring a project based on this repository  
1. Download this project as an archive to your computer or clone the repository (after cloning, proceed immediately to step 4).  
2. Move the archive to the working directory.  
3. Unzip this archive.  
4. Change the name of the **EmptyTask** folder to match the file requirements (e.g. 2026_PT_Ivanov_I_I_Lab_1).  
5. Navigate to the renamed directory.  
6. Go to https://gitlab.com and create an empty repository there, without Readme.md, with the same name as in step 4.  
7. Run the commands specified on https://gitlab.com.  
    7.1 To push an existing project (Push an existing folder)  
    7.2 To push an existing repository (Push an existing repository)   
8. Open the solution and implement the required functionality.  
9. Do not rename the projects inside.  


## Russian (Русский)  

### Общие рекомендации  
* Каждый проект, который создается на парах или самостоятельно, должен работать надлежащим образом и быть правильно настроен.  
* Перед сдачей проекта Вы должны убедиться не только в том, что у вас выполняются все тесты Юнит, но и в том, что с вашим кодом все в порядке.  
* Это означает, что в нем **не только должны отсутствовать ошибки во время компиляции, но и устранены все варнинги**.  
* Добавление новых варнингов в блок <NoWarn></NoWarn> (или другие эквивалентные действия) исключительно по согласованию с преподавателем.  
* Указанный ниже блок настройки проекта (*.csproj) изменению не подлежит за исключением описаных выше случаев  
````  
<PropertyGroup> 
<OutputType>Exe</OutputType> 
<TargetFramework>NET8.0</TargetFramework> 
<EnableNETAnalyzers>true</EnableNETAnalyzers> 
<AnalysisMode>AllEnabledByDefault</AnalysisMode> 
<CodeAnalysisTreatWarningsAsErrors>false</CodeAnalysisTreatWarningsAsErrors> 
<NoWarn>SA0001,SA1633</NoWarn> 
</PropertyGroup> 
````
### Донастройка проекта на основе этого репозитория  
1. Загружаем этот проект как архив к себе на компьютер или клонируем репозиторий (после клонирования сразу переходим на пункт 4.).  
2. Переносим архив в рабочий каталог  
3. Распаковываем этот архив  
4. Меняем название папки **EmptyTask** в соответствии с требованиями к файлам (например 2026_PT_Ivanov_I_I_Lab_1)  
5. Переходим к переименованному каталогу.
6. Переходим на https://gitlab,.com создаем там пустой репозиторий без Readme.md с таким же названием, что и в пункте 4  
7. Выполняем те команды, которые прописаны на https://gitlab.com  
    7.1 чтобы запушить существующий проект (Push an existing folder)    
    7.2 чтобы запушить существующий репозиторий (Push an existing repository)    
8. Открываем солюшен и реализуем требуемый функционал.  
9. Не переименовываем проекты внутри.  

## Ukrainian (Українська)

### Загальні рекомендації  
* Кожен проект, який створюється на парах чи самостійно, повинен працювати належним чином та бути правильно налаштований.  
* Перед складанням проекту Ви повинні переконатися не тільки в тому, що у вас виконуються всі тести Юніт, але й у тому, що з вашим кодом все гаразд.  
* Це означає, що в ньому **не тільки повинні бути відсутні помилки під час компіляції, а й усунуті всі варнінги**.  
* Додавання нових варнінгів до блоку <NoWarn></NoWarn> (або інших еквівалентних дій) виключно за погодженням з викладачем.  
* Наведений нижче блок налаштування проекту (*.csproj) зміні не підлягає за винятком описаних вище випадків   
````
<PropertyGroup>
<OutputType>Exe</OutputType>
<TargetFramework>NET8.0</TargetFramework>
<EnableNETAnalyzers>true</EnableNETAnalyzers>
<AnalysisMode>AllEnabledByDefault</AnalysisMode>
<CodeAnalysisTreatWarningsAsErrors>false</CodeAnalysisTreatWarningsAsErrors>
<NoWarn>SA0001,SA1633</NoWarn>
</PropertyGroup>
````


### Доналаштування проекту на основі цього репозиторію  
1. Завантажуємо цей проет як архів до себе на комп'ютер або клонуємо репозиторій (після клонування одразу переходимо на пункт 4.).  
2. Переносимо архів до робочого каталогу  
3. Розпаковуємо цей архив  
4. Міняємо назву папки **EmptyTask** відповідно до вимог до файлів (нариклад 2026_PT_Ivanov_I_I_Lab_1)  
5. Переходимо до переіменованого каталогу.  
6. Переходимо на https://gitlab,.com створюємо там порожній репозиторій без Readme.md з такою самою назвою що і у пункті 4  
7. Виконуємо ті команди що прописані на https://gitlab.com  
  7.1 щоб запушити існуючий проект (Push an existing folder)  
  7.2 щоб запушити існуючий репозиторій (Push an existing repository)  
8. Відкриваємо солюшен та реалізуємо протрібний функціонал.  
9. Не переіменовуємо проекти що всередині.  
