using Microsoft.Extensions.DependencyInjection;
using Serilog;
using SlugEnt;
using SlugEnt.ConcurrentEngineQueue;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using Console = Colorful.Console;

namespace Sample.ConcurEngine
{
    class Program
	{
		//public static List<ProcessingTask> _masterTasks = new List<ProcessingTask>();
        public static MasterTasks _masterTasks = new MasterTasks();


		static async Task Main(string[] args)
		{
			Console.WriteLine("Hello World!");

			Console.WriteLine("Engine New");
			Example_New();
			/*

			*/
		}


		/// <summary>
		/// In this  sample, we create 8 tasks and 4 jobs.  Each of the jobs does one or more tasks.  The tasks are defined as methods later in this file.
		/// 
		/// </summary>
        private static void Example_New () {
            ConcurrentEngine concurrentEngine = new ConcurrentEngine();
			
            
            // Load tasks into Task Table
            int i = 0;
			_masterTasks.Add(EnumTaskIDs.TakeOutGarbage,EnumProcessingTaskSpeed.Fast,TaskTakeOutGarbage);
            _masterTasks.Add(EnumTaskIDs.WashDishes, EnumProcessingTaskSpeed.Slow, TaskWashDishes);
            _masterTasks.Add(EnumTaskIDs.WashCar, EnumProcessingTaskSpeed.Slow, TaskWashCar);
            _masterTasks.Add(EnumTaskIDs.WashLaundry, EnumProcessingTaskSpeed.Slow, TaskLaundryWashed);
            _masterTasks.Add(EnumTaskIDs.DryLaundry, EnumProcessingTaskSpeed.Fast, TaskLaundryDried);
            _masterTasks.Add(EnumTaskIDs.FoldLaundry, EnumProcessingTaskSpeed.Moderate, TaskLaundryFolder);
            _masterTasks.Add(EnumTaskIDs.EatDinner, EnumProcessingTaskSpeed.Moderate, TaskDinner);
            _masterTasks.Add(EnumTaskIDs.EatBreakfast, EnumProcessingTaskSpeed.Fast, Task_EatBreakfast);


            concurrentEngine.Start();


			// First we define jobs.
			// 2 ways, define the Job and required parameters and manually add to the engine's jobs or in a single call.

			// Job - Check for chores
			DayTimeInterval dayTimeIntervalChores = new DayTimeInterval("4am", "8pm");
            TimeUnit checkIntervalChores = new TimeUnit("1m");
            PeriodicJob jobChoress = new PeriodicJob("Do Chores", JobMethod_DoChores, dayTimeIntervalChores, checkIntervalChores, concurrentEngine.AddTask);
            concurrentEngine.AddJob(jobChoress);


			// Single call method:
			concurrentEngine.AddNewJob("Eat Breakfast", JobMethod_EatBreakfast, "2am","10pm","1m");
            concurrentEngine.AddNewJob("Do Dinner",
                                       JobMethod_Dinner,
                                       "3pm",
                                       "8pm",
                                       "1m");

            while (true) {Thread.Sleep(1000);}
			concurrentEngine.Stop();

        }


        /// <summary>
        /// Defines a sample job - for doing chores.  It does 3 tasks inside of it - washing the car, taking out the garbage and drying the laundry.  Each time this job is run, it creates new instances of these tasks and adds them to the engine to be processed.
        /// </summary>
        /// <param name="addTaskMethod"></param>
        /// <returns></returns>
        public static bool JobMethod_DoChores (Action<ProcessingTask> addTaskMethod) {
            ProcessingTask task = _masterTasks.Clone(EnumTaskIDs.WashCar,"Porsche");
            addTaskMethod(task);

            ProcessingTask task2 = _masterTasks.Clone(EnumTaskIDs.DryLaundry, "Dry the Laundry");
			addTaskMethod(task2);

            ProcessingTask task3 = _masterTasks.Clone(EnumTaskIDs.TakeOutGarbage, "Take out all garbage");
            addTaskMethod(task3);

            return true;
        }


        public static bool JobMethod_Dinner(Action<ProcessingTask> addTaskMethod)
        {
            ProcessingTask task = _masterTasks.Clone(EnumTaskIDs.EatDinner, "Eat Dinner");
            addTaskMethod(task);
            return true;
        }



        public static bool JobMethod_EatBreakfast (Action<ProcessingTask> addTaskMethod) {
			ProcessingTask task = _masterTasks.Clone(EnumTaskIDs.EatBreakfast, "Western Omelete");
			addTaskMethod(task);
            return true;
        }


        public static bool Task_EatBreakfast (object a) {
			Console.WriteLine("Eating Breakfast: [ "+ a.ToString() + " ]");
            return true;
        }


		public static bool TaskWashCar(object a)
		{
			Thread.Sleep(1500);
			int sleep = RandomSleep(15);
			Console.WriteLine("Wash the {0} - slept: {1}", a.ToString(), sleep);
			return true;
		}


		public static bool TaskTakeOutGarbage(object a)
		{
			int sleep = RandomSleep(3);
			Console.WriteLine("Garbage taken to curb by {0}  - slept: {1}", a.ToString(), sleep);
			return true;
		}



		public static bool TaskWashDishes (object a)
		{
			int sleep = RandomSleep(3);
			Console.WriteLine("Dishes Washed.  Wife happy - Good Job {0} - slept: {1}", a.ToString(), sleep);
			return true;
		}


		public static bool TaskLaundryWashed(object a)
		{
			throw new ApplicationException();
			int sleep = RandomSleep(1);
			Console.WriteLine("Laundry in washer - {0} slept: {1}" ,a.ToString(), sleep);
			return true;
		}


		public static bool TaskLaundryDried(object a)
		{
			int sleep = RandomSleep(1);
			Console.WriteLine("Laundry in dryer {0}  - slept: {1}",a.ToString(), sleep);
			return true;
		}


		public static bool TaskLaundryFolder(object a)
		{
			int sleep = RandomSleep(6);
			Console.WriteLine("Laundry has been folded {0} - slept: {1}",a.ToString(), sleep);
			return true;
		}


		public static bool TaskDinner(object a)
		{
			int sleep = RandomSleep(4);
			Console.WriteLine("Dinner has been served {0} - slept: {1}", a.ToString(),sleep);
			return true;
		}


		public static int RandomSleep (int factor) {
			Random random = new Random(); 


			int sleepTime = random.Next(1000 * factor);
			Thread.Sleep(sleepTime);
			return sleepTime;
		}



        private static void ConfigureServices(IServiceCollection services) {
            services.AddLogging(configure => configure.AddSerilog());



        }
	}
}
