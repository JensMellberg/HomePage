using HomePage.Model;

namespace HomePage.Chores
{
    public class VacuumChore(ChoreModel source) : BaseChore(source)
    {
        public const string ChoreId = "Vacuum";

        protected override DateTime GetNextDate() => GetLastUpdatedDate.AddDays(7);
    }
}
