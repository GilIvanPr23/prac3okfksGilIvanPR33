namespace prac3okfcsGilIvanPR33
{
    using CinemaTicketSystem;
     public class UnitTest1
    {
        [Fact]
         public void TestBasePriceBuilet1()
        {
            
            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 30;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek)1;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(300, rez);
        }



        [Fact]
        public void TestChildrenBuilet1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 5;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(0, rez);
        }

        [Fact]
        public void TestChildrenBuilet2()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 14;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(180, rez);
        }

        [Fact]
        public void TestStudentBuilet1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 20;
            ticketRequest.IsStudent = true;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(240, rez);
        }

        [Fact]
        public void TestStudentBuilet2()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 20;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(300, rez);
        }

        [Fact]
        public void TestStudentBuilet3()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 30;
            ticketRequest.IsStudent = true;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(300, rez);
        }

        [Fact]
        public void TestWednesdayBuilet1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 30;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 3;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(210, rez);
        }

        [Fact]
        public void TestRiseBuilet1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 30;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("08:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(255, rez);
        }

        [Fact]
        public void TestVipBuilet1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 30;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = true;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("15:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(600, rez);
        }

        [Fact]
        public void TestVipBuilet2()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 30;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = true;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("08:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(510, rez);
        }


        [Fact]
        public void TestManySaleBuilet1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 20;
            ticketRequest.IsStudent = true;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 3;
            ticketRequest.SessionTime = TimeSpan.Parse("08:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(210, rez);
        }

        [Fact]
        public void TestManySaleBuilet2()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 20;
            ticketRequest.IsStudent = true;
            ticketRequest.IsVip = true;
            ticketRequest.Day = (DayOfWeek) 3;
            ticketRequest.SessionTime = TimeSpan.Parse("08:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(420, rez);
        }

        [Fact]
        public void TestMinVozrast1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 0;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(0, rez);
        }

        [Fact]
        public void TestMaxVozrast1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 120;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(150, rez);
        }

        [Fact]
        public void TestMaxPensioner1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 80;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(150, rez);
        }

        [Fact]
        public void TestGranic1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 5;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(0, rez);
        }

        [Fact]
        public void TestGranic2()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 6;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 2;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(210, rez);
        }

        [Fact]
        public void TestGranic3()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 17;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(180, rez);
        }

        [Fact]
        public void TestGranic4()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 18;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(300, rez);
        }

        [Fact]
        public void TestGranic5()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 25;
            ticketRequest.IsStudent = true;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(240, rez);
        }

        [Fact]
        public void TestGranic6()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 26;
            ticketRequest.IsStudent = true;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(300, rez);
        }

        [Fact]
        public void TestGranic7()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 64;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(300, rez);
        }

        [Fact]
        public void TestGranic8()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 65;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            decimal rez = ticketPriceCalculator.CalculatePrice(ticketRequest);

            Assert.Equal(150, rez);
        }

        [Fact]
        public void TestException1()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = -1;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            var rez = Assert.Throws<ArgumentOutOfRangeException>(() => ticketPriceCalculator.CalculatePrice(ticketRequest));

            Assert.Equal("Age", rez.ParamName);
            
        }

        [Fact]
        public void TestException2()
        {

            TicketRequest ticketRequest = new TicketRequest();
            ticketRequest.Age = 150;
            ticketRequest.IsStudent = false;
            ticketRequest.IsVip = false;
            ticketRequest.Day = (DayOfWeek) 1;
            ticketRequest.SessionTime = TimeSpan.Parse("14:00:00");
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            var rez = Assert.Throws<ArgumentOutOfRangeException>(() => ticketPriceCalculator.CalculatePrice(ticketRequest));
            

            Assert.Equal("Age", rez.ParamName);
        }

        [Fact]
        public void TestException3()
        {

            TicketRequest ticketRequest = null;
            
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            

            var rez = Assert.Throws<ArgumentNullException>(() => ticketPriceCalculator.CalculatePrice(ticketRequest));

            Assert.Equal("request", rez.ParamName);
        }
    }
}