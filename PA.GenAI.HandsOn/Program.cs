using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.PromptTemplates.Handlebars;
using PA.GenAI.HandsOn;

string filePath = Path.GetFullPath("appsettings.json");
var config = new ConfigurationBuilder()
    .AddJsonFile(filePath)
    .Build();

// Set your values in appsettings.json
string apiKey = config["PROJECT_KEY"]!;
string endpoint = config["PROJECT_ENDPOINT"]!;
string deploymentName = config["DEPLOYMENT_NAME"]!;
//Deployment Name: semantic-kernal-poc-gpt-4o
//api key : 85pFtA73e61hMIwFUxRmTdnWswnGMe2PPLVZMqKH0fyUTfAPy9LgJQQJ99BJACYeBjFXJ3w3AAABACOGCDvo
//Projet End point : https://semantic-kernal-poc.openai.azure.com/



// Create a kernel with Azure OpenAI chat completion
var builder = Kernel.CreateBuilder().AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);
Kernel kernel = builder.Build();

var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

// Add a plugin to the kernel*
kernel.Plugins.AddFromType<FlightBookingPlugin>("FlightBookingPlugin");

// Configure function choice behavior
OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

// Add the permission filter to the kernel
kernel.FunctionInvocationFilters.Add(new PermissionFilter());
// Add filters to the kernel
kernel.FunctionInvocationFilters.Add(new DevOpsPermissionFilter());

#region "Basic chat completion test"
// Test the chat completion service
/*
var result = await kernel.InvokePromptAsync("Give me a list of 10 breakfast foods with eggs and cheese");
Console.WriteLine(result);
*/

#endregion

#region "Semantic Template & handleBar template
//// Create the chat history
//var chatHistory = new ChatHistory();
//chatHistory.AddSystemMessage("The year is 2025 and the current month is November. I am living in US now.");
//AddUserMessage("When would the day light savings time starts again?");

//// Get the reply from the chat completion service
//ChatMessageContent reply = await chatCompletionService.GetChatMessageContentAsync(
//    chatHistory,
//    kernel: kernel
//);

//Console.WriteLine("Assistant: " + reply.ToString());
//chatHistory.AddAssistantMessage(reply.ToString());

//// Create a semantic kernel prompt template
//var skTemplateFactory = new KernelPromptTemplateFactory();
//var skPromptTemplate = skTemplateFactory.Create(new PromptTemplateConfig(
//    """
//     You are a helpful career advisor. Based on the users's {{$skills}} and {{$interest}}, suggest up to 5 suitable roles.
//     Return the output as JSON in the following format:
//     "Role Recommendations":
//     {
//     "recommendedRoles": [],
//     "industries": [],
//     "estimatedSalaryRange": ""
//     }

//     My skills are: . My interests are: . What are some roles that would be suitable for me?
//     """
//));


//// Render the Semantic Kernel prompt with arguments
//var skRenderedPrompt = await skPromptTemplate.RenderAsync(
//    kernel,
//    new KernelArguments
//    {
//        ["skills"] = "Software Engineering, C#, Python, Drawing, Guitar, Dance",
//        ["interests"] = "Education, Psychology, Programming, Helping Others"
//    }
//);


//// Add the Semantic Kernel prompt to the chat history and get the reply
//chatHistory.AddUserMessage(skRenderedPrompt);
//await GetReply();

//// Create a handlebars template
//var hbTemplateFactory = new HandlebarsPromptTemplateFactory();
//var hbPromptTemplate = hbTemplateFactory.Create(new PromptTemplateConfig()
//{
//    TemplateFormat = "handlebars",
//    Name = "MissingSkillsPrompt",
//    Template = """
//             <message role="system">
//             Instructions: You are a career advisor. Analyze the skill gap between 
//             the user's current skills {{currentSkills}} and the requirements of the target roles {{targetRole}}.
//             </message>
//             <message role="user">Target Role: </message>
//             <message role="user">Current Skills: </message>

//             <message role="assistant">
//             "Skill Gap Analysis":
//             {
//                 "missingSkills": [],
//                 "coursesToTake": [],
//                 "certificationSuggestions": []
//             }
//             </message>
//         """
//}
//);


//// Render the Handlebars prompt with arguments
//var hbRenderedPrompt = await hbPromptTemplate.RenderAsync(
//    kernel,
//    new KernelArguments
//    {
//        ["targetRole"] = "Game Developer",
//        ["currentSkills"] = "Software Engineering, C#, Python, Drawing, Guitar, Dance"
//    }
//);


//// Add the Handlebars prompt to the chat history and get the reply
//chatHistory.AddUserMessage(hbRenderedPrompt);
//await GetReply();

//// Get a follow-up prompt from the user
//Console.WriteLine("Assistant: How can I help you?");
//Console.Write("User: ");
//string input = Console.ReadLine()!;


#endregion

#region "Semantic Kernal Plugin - Flight Booking"
//var chatHistory = new ChatHistory();
//chatHistory.AddSystemMessage("The year is 2025 and the current month is Nov");

//// Add the user input to the chat history and get the reply
//AddUserMessage("Find me a flight to India on the Dec 19");
//await GetReply();
//GetInput();
//await GetReply();

#endregion

#region "Looped Chat with User Input"
//void GetInput()
//{
//    Console.Write("User: ");
//    string input = Console.ReadLine()!;
//    chatHistory.AddUserMessage(input);
//}

//async Task GetReply()
//{
//    ChatMessageContent reply = await chatCompletionService.GetChatMessageContentAsync(
//        chatHistory,
//        executionSettings: openAIPromptExecutionSettings,
//        kernel: kernel
//    );
//    Console.WriteLine("Assistant: " + reply.ToString());
//    chatHistory.AddAssistantMessage(reply.ToString());
//}

//void AddUserMessage(string msg)
//{
//    Console.WriteLine("User: " + msg);
//    chatHistory.AddUserMessage(msg);
//}

#endregion

#region "Devops Plugin"
// Create a kernel builder with Azure OpenAI chat completion
//var builder = Kernel.CreateBuilder();
//builder.AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);
//var kernel = builder.Build();

// Import plugins to the kernel
kernel.ImportPluginFromType<DevopsPlugin>();

// Create prompt execution settings
//OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
//{
//    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
//};

// Create chat history
//var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();
ChatHistory chatHistory = [];

// Create a kernel function to deploy the staging environment
var deployStageFunction = kernel.CreateFunctionFromPrompt(
promptTemplate: @"This is the most recent build log:
    

 If there are errors, do not deploy the stage environment. Otherwise, invoke the stage deployment function",
functionName: "DeployStageEnvironment",
description: "Deploy the staging environment"
);

kernel.Plugins.AddFromFunctions("DeployStageEnvironment", [deployStageFunction]);

// Create a handlebars prompt
string hbprompt = """
     <message role="system">Instructions: Before creating a new branch for a user, request the new branch name and base branch name/message>
     <message role="user">Can you create a new branch?</message>
     <message role="assistant">Sure, what would you like to name your branch? And which base branch would you like to use?</message>
     <message role="user"></message>
     <message role="assistant">
     """;

// Create the prompt template config using handlebars format
var templateFactory = new HandlebarsPromptTemplateFactory();
var promptTemplateConfig = new PromptTemplateConfig()
{
    Template = hbprompt,
    TemplateFormat = "handlebars",
    Name = "CreateBranch",
};

// Create a plugin function from the prompt
var promptFunction = kernel.CreateFunctionFromPrompt(promptTemplateConfig, templateFactory);
var branchPlugin = kernel.CreatePluginFromFunctions("BranchPlugin", [promptFunction]);
kernel.Plugins.Add(branchPlugin);

// Add filters to the kernel

Console.WriteLine("Press enter to exit");
Console.WriteLine("Assistant: How may I help you?");
Console.Write("User: ");

string input = Console.ReadLine()!;

// User interaction logic

while (input != "") 
{
    chatHistory.AddUserMessage(input);
    await GetReply();
    input = GetInput();
}

string GetInput() 
{
    Console.Write("User: ");
    string input = Console.ReadLine()!;
    chatHistory.AddUserMessage(input);
    return input;
}

async Task GetReply() 
{
    ChatMessageContent reply = await chatCompletionService.GetChatMessageContentAsync(
        chatHistory,
        executionSettings: openAIPromptExecutionSettings,
        kernel: kernel
    );
    Console.WriteLine("Assistant: " + reply.ToString());
    chatHistory.AddAssistantMessage(reply.ToString());
}

#endregion

Console.ReadLine();


class DevopsPlugin
{
    // Create a kernel function to build the stage environment
    [KernelFunction("BuildStageEnvironment")]
    public string BuildStageEnvironment()
    {
        return "Stage build completed.";
    }

    [KernelFunction("DeployToStage")]
    public string DeployToStage()
    {
        return "Staging site deployed successfully.";
    }

    [KernelFunction("DeployToProd")]
    public string DeployToProd()
    {
        return "Production site deployed successfully.";
    }

    [KernelFunction("CreateNewBranch")]
    public string CreateNewBranch(string branchName, string baseBranch)
    {
        return $"Created new branch `{branchName}` from `{baseBranch}`";
    }

    [KernelFunction("ReadLogFile")]
    public string ReadLogFile()
    {
        string content = File.ReadAllText($"Files/build.log");
        return content;
    }
}

// Create a function filter