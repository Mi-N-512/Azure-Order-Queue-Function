using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Queue;
using System;
using System.Threading.Tasks;

namespace FunctionToQueue
{
    public static class HttpToQueue
    {
        [FunctionName("HttpToQueue")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("HTTP insert data into Azure Queue Storage.");

            string message = req.Query["order"];

            if (string.IsNullOrEmpty(message))
            {
                return new BadRequestObjectResult("Pass an 'order' in the query string.");
            }

            string connectionString = FunctionStorageSettings.Require("AzureWebJobsStorage");

            try
            {
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);
                CloudQueueClient queueClient = storageAccount.CreateCloudQueueClient();

                CloudQueue queue = queueClient.GetQueueReference(FunctionStorageSettings.Require("QueueName"));
                await queue.CreateIfNotExistsAsync();

                CloudQueueMessage queueMessage = new CloudQueueMessage(message);

                await queue.AddMessageAsync(queueMessage);

                return new OkObjectResult($"'{message}' added to the queue successfully.");
            }
            catch (Exception ex)
            {
                log.LogError($"Error occurred while adding message to the queue: {ex.Message}");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

//?order=thisisatest
