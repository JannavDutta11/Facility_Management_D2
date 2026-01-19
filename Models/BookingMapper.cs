namespace Facility_Management_D2.Models
{
    public class BookingMapper
    {
        public static BookingReadModel ToReadModel(Booking booking)
        {
            return new BookingReadModel
            {
                BookingId = booking.BookingId,
                ResourceId = booking.ResourceId,

                n
                Status = booking.Status.ToString(),

                StartTime = booking.StartTime,
                EndTime = booking.EndTime,

                CreatedByUserId = booking.UserId.ToString(),
                Purpose = booking.Purpose,
                RequestedCapacity = booking.NumberOfUsers
            };
        }
    }
}

