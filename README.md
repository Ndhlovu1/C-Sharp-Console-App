# .Net Project Creation


## Creating a New Project

### Using CMD Palet

1. `Ctrl + Shift + P` to open the command pallet in vsCode

2. `.net new project` : click first option and see a nice list

3. Select a Console App

4. Select a folder you want to keep it in

5. Give it a name

6. After Enter -> Click `Create Project` and put it in a folder with the same name as it is useful

7. Trust the authors and you are done

### Writing Code

1. In Program.cs is where the code will go into

2. In terminal - `dotnet run .\Program.cs`

3. You will see a "Hello World" Message

### Configuring Project Settings

1. Configure the *.csproj* file. The name of the file will match the name of the project

2. This is the blueprint of the project to ensure everything runs smoothly

3.  The data uses XML and Tags

4. The Project tag tells us the type of data to live within it and it changes depending on the type of project

5. This is often not necessary to modify or know more info about it

### Adding Packages

1. nuget is used to add packages

2. Install a package -> `Ctrl + Shift + P` then `>add nuget package` then type the name of the nuget package`>Pastel` then select the initial package

3. You can read up on using it in the code e.g. `Console.WriteLine("The result is: ".Pastel(Color.Green));`

### Building & Running the Application

1. `Ctrl + Shift + P`  then `>.net build` 0r  then `dotnet build`

2. To clean the project `dotnet clean` Clean it if you accidentally created some files that wont run or to clean the cache, it will remove all binaries


### Project Structure & File organization - These are shareables

1. Program.cs is the entry point of the app and this is where execution begins. Not all others use this as the start

2. .csproj file talks about how the project settings, dependencies and configuration how to build the project

3. bin folder this is where the compiled files are stored ususally not for human readable. The executable files are ran by the app but not end user. the dlls are the libraries ran within our work

4. obj is involved in the build process and it stores intermediate files while compilation takes place. Veriffy files within this


### Best File Organization

1. Seperation of Concerns - Divide a program into distinct sections either on features or functionality of the application. E.G. a photo generation app

e.g.            | USERS     |   PHOTOS      |    COMMENTS
                _________________________________

DATABASE/            | user data | photo data    | Comment Data
                _________________________________

INTERMEDIARY/    |   user    | photo         | Comment

                _________________________________

DISPLAY/         | User   | Photo   | Comment


2. File Naming : Pascal, Camel or Common Conventions

3. Refactoring : Clean and Organized, 

4. Documentation : Add a ReadMe.md into the project, Internal Comments e.g. 





