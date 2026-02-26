public class ScheduleRepository : LScheduleRepository
{
    public List<BellSchedule> GetBellSchedule(string group)
    {
        if (group == "1" || group == "2" || group == "3" || group == "4")
        {
            return new List<BellSchedule>
            {
                new BellSchedule { LessonNumber = 1, StartTime = "8:30", EndTime = "9:10", BreakTime = "10 мин" },
                new BellSchedule { LessonNumber = 2, StartTime = "9:20", EndTime = "10:00", BreakTime = "Столовая-20 мин" },
                new BellSchedule { LessonNumber = 3, StartTime = "10:20", EndTime = "11:00", BreakTime = "15 мин" },
                new BellSchedule { LessonNumber = 4, StartTime = "11:15", EndTime = "11:55", BreakTime = "15 мин" },
                new BellSchedule { LessonNumber = 5, StartTime = "12:10", EndTime = "12:50", BreakTime = "Конец занятий" }
            };
        }

        if (group == "5" || group == "6" || group == "7")
        {
            return new List<BellSchedule>
            {
                new BellSchedule { LessonNumber = 1, StartTime = "8:30", EndTime = "9:10", BreakTime = "10 мин" },
                new BellSchedule { LessonNumber = 2, StartTime = "9:20", EndTime = "10:00", BreakTime = "20 мин" },
                new BellSchedule { LessonNumber = 3, StartTime = "10:20", EndTime = "11:00", BreakTime = "Столовая-15 мин" },
                new BellSchedule { LessonNumber = 4, StartTime = "11:15", EndTime = "11:55", BreakTime = "15 мин" },
                new BellSchedule { LessonNumber = 5, StartTime = "12:10", EndTime = "12:50", BreakTime = "10 мин" },
                new BellSchedule { LessonNumber = 6, StartTime = "13:00", EndTime = "13:40", BreakTime = "Конец занятий" }
            };
        }

        if (group == "8" || group == "9" || group == "10" || group == "11")
        {
            return new List<BellSchedule>
            {
                new BellSchedule { LessonNumber = 1, StartTime = "8:30", EndTime = "9:10", BreakTime = "10 мин" },
                new BellSchedule { LessonNumber = 2, StartTime = "9:20", EndTime = "10:00", BreakTime = "20 мин" },
                new BellSchedule { LessonNumber = 3, StartTime = "10:20", EndTime = "11:00", BreakTime = "15 мин" },
                new BellSchedule { LessonNumber = 4, StartTime = "11:15", EndTime = "11:55", BreakTime = "Столовая-15 мин" },
                new BellSchedule { LessonNumber = 5, StartTime = "12:10", EndTime = "12:50", BreakTime = "10 мин" },
                new BellSchedule { LessonNumber = 6, StartTime = "13:00", EndTime = "13:40", BreakTime = "5 мин" },
                new BellSchedule { LessonNumber = 7, StartTime = "13:45", EndTime = "14:25", BreakTime = "Конец занятий" }
            };
        }
        return new List<BellSchedule>();
    }
}