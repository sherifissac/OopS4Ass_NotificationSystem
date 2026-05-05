namespace OopS4Ass_Notification_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //Instantiate Notification classes
            Notification emailNotification = new EmailNotification();
            Notification smsNotification = new SMSNotification();
            Notification pushNotification = new PushNotification();
            
            //Instantiate NotificationService class
            NotificationService notificationService = new NotificationService();

            notificationService.Process(emailNotification);
            notificationService.Process(smsNotification);
            notificationService.Process(pushNotification);
        }

        
        //Basic abstract Class
        public abstract class Notification
        {
            public abstract void Send();
        }
        // EmailNotification inhirits Notification class
        public class EmailNotification : Notification
        {
            public override void Send()
            {
                Console.WriteLine("\t-Send Email Notification");
            }
        }
        // SMSNotification inhirits Notification class
        public class SMSNotification : Notification
        {
            public override void Send()
            {
                Console.WriteLine("\t-Send SMS Notification");
            }
        }
        // PushNotification inhirits Notification class
        public class PushNotification : Notification
        {
            public override void Send()
            {
                Console.WriteLine("\t-Send Push Notification");
            }
        }

        public class NotificationService
        {
            public void Process(Notification notification)
            {
                // Upcasting: restore notification class to base class

                Console.WriteLine("Upcasting : ");
                notification.Send();

                // Downcasting: validate notification class

                Console.WriteLine("Downcasting");
                if (notification is EmailNotification emailNotification)
                {
                    Console.WriteLine("\t-Process Email Notification");
                    emailNotification.Send();
                }
                else if (notification is SMSNotification smsNotification)
                {
                    Console.WriteLine("\t-Process SMS Notification");
                    smsNotification.Send();
                }
                else if (notification is PushNotification pushNotification)
                {
                    Console.WriteLine("\t-Process Push Notification");
                    pushNotification.Send();
                }
            }
        }

    }
}