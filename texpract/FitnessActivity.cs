using System;

namespace texpract
{
    public class FitnessActivity
    {
        public ActivityType Type { get; set; }
        public int CaloriesBurned { get; set; }
        public bool IsOutdoor { get; set; }

        public FitnessActivity() { }

        public FitnessActivity(ActivityType type, int caloriesBurned, bool isOutdoor)
        {
            if (caloriesBurned < 0)
                throw new ArgumentException("Кількість спалених калорій не може бути від'ємною.");

            Type = type;
            CaloriesBurned = caloriesBurned;
            IsOutdoor = isOutdoor;
        }
    }
}