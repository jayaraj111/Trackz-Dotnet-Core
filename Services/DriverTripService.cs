using AdminDashboard.Data;
using AdminDashboard.DtoModels;
using AdminDashboard.Models;
using AdminDashboard.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace AdminDashboard.Services;


public class DriverTripService : IDriverTripService
{
    private readonly AppDbContext _context;

    public DriverTripService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TodayTripResponse>> GetTodayTrips(int driverId,int companyId)
    {
        var today = DateTime.Today;

        var trips = await _context.Trips
            .AsNoTracking()
            .Where(t =>
                t.DriverId == driverId &&
                t.CompanyId == companyId &&
                t.TripDate == today &&
                t.Status != 'X')
            .Select(t => new
            {
                t.TripId,
                t.TripDate,
                t.SessionName,
                t.Status,
                Route = new
                {
                    t.Route.RouteId,
                    t.Route.RouteName,
                    t.Route.StartLocationLat,
                    t.Route.StartLocationLng,
                    t.Route.EndLocationLat,
                    t.Route.EndLocationLng
                },
                Vehicle = new
                {
                    t.Vehicle.VehicleId,
                    t.Vehicle.RegistrationNumber,
                    t.Vehicle.BeaconId
                }
            })
            .ToListAsync();

        var response = new List<TodayTripResponse>();

        foreach (var trip in trips)
        {
            var stops = await _context.RouteStops
                .AsNoTracking()
                .Where(rs => rs.RouteId == trip.Route.RouteId)
                .OrderBy(rs => rs.StopOrder)
                .Select(rs => new StopWithPassengersDto
                {
                    StopId = rs.StopId,
                    StopName = _context.Stops
                        .Where(s => s.StopId == rs.StopId)
                        .Select(s => s.StopName)
                        .FirstOrDefault() ?? "",
                    Latitude = _context.Stops
                        .Where(s => s.StopId == rs.StopId)
                        .Select(s => s.Latitude)
                        .FirstOrDefault().ToString() ?? "",
                    Longitude = _context.Stops
                        .Where(s => s.StopId == rs.StopId)
                        .Select(s => s.Longitude)
                        .FirstOrDefault().ToString() ?? "",
                    PlannedArrivalTime = rs.PlannedArrivalTime,

                    Passengers = _context.RoutePassengers
                        .Where(rp =>
                            rp.RouteId == rs.RouteId &&
                            rp.StopId == rs.StopId &&
                            rp.Status == 'Y')
                        .Select(rp => new PassengerDto
                        {
                            PassengerId = rp.UserId,
                            PassengerName = rp.User!.FullName
                        })
                        .ToList()
                })
                .ToListAsync();

            response.Add(new TodayTripResponse
            {
                TripId = trip.TripId,
                TripDate = trip.TripDate,
                Session = trip.SessionName,
                Status = trip.Status.ToString(),

                Route = new RouteDto
                {
                    RouteId = trip.Route.RouteId,
                    RouteName = trip.Route.RouteName,
                    StartLocationLat = trip.Route.StartLocationLat.ToString(),
                    StartLocationLng = trip.Route.StartLocationLng.ToString(),
                    EndLocationLat = trip.Route.EndLocationLat.ToString(),
                    EndLocationLng = trip.Route.EndLocationLng.ToString()
                },

                Vehicle = new VehicleDto
                {
                    VehicleId = trip.Vehicle.VehicleId,
                    RegistrationNumber = trip.Vehicle.RegistrationNumber,
                    BeaconId = trip.Vehicle.BeaconId
                },

                Stops = stops
            });
        }

        return response;
    }

    public async Task<TripDetailsDto?> StartTrip(int tripId,int driverId,int companyId)
    {
        var trip = await _context.Trips.FirstOrDefaultAsync(t =>
            t.TripId == tripId &&
            t.DriverId == driverId &&
            t.CompanyId == companyId &&
            t.Status == 'P');

        if (trip == null)
            return null;

        trip.Status = 'S';
        trip.ActualStartTime = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new TripDetailsDto
        {
            TripId = trip.TripId,
            TripDate = trip.TripDate,
            Session = trip.SessionName,
            Status = trip.Status.ToString(),
            ActualStartTime = trip.ActualStartTime
        };
    }

    public async Task<TripDetailsDto?> EndTrip(int tripId,int driverId,int companyId)
    {
        var trip = await _context.Trips.FirstOrDefaultAsync(t =>
            t.TripId == tripId &&
            t.DriverId == driverId &&
            t.CompanyId == companyId &&
            t.Status == 'S');

        if (trip == null)
            return null;

        trip.Status = 'C';
        trip.ActualEndTime = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new TripDetailsDto
        {
            TripId = trip.TripId,
            TripDate = trip.TripDate,
            Session = trip.SessionName,
            Status = trip.Status.ToString(),
            ActualEndTime = trip.ActualEndTime
        };
    }

    public async Task<TripLocationLogResponse?> LogTripLocation(int tripId,int driverId,int companyId,TripLocationLogRequest request)
    {
        bool validTrip = await _context.Trips.AnyAsync(t =>
            t.TripId == tripId &&
            t.DriverId == driverId &&
            t.CompanyId == companyId &&
            t.Status == 'S');

        if (!validTrip)
            return null;

        var log = new TripLocationLog
        {
            TripId = tripId,
            CompanyId = companyId,
            DriverId = driverId,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _context.TripLocationLogs.Add(log);
        await _context.SaveChangesAsync();

        return new TripLocationLogResponse
        {
            Id = log.TripLocationLogId,
            TripId = log.TripId,
            Latitude = log.Latitude,
            Longitude = log.Longitude,
            LoggedAt = log.LoggedAt
        };
    }


}

