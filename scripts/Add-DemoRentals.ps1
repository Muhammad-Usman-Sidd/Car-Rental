$ErrorActionPreference = 'Stop'
$api = 'http://localhost:5080/api/rentals'
$existing = (Invoke-RestMethod $api).bookingNumber

# Booking, plate, category, days ago, delivery odometer, return hours and distance (if returned)
$examples = @(
    @('BK-1045', 'LNX 284', 'SmallCar', 1, 15280),
    @('BK-1044', 'TRK 912', 'Truck', 1, 42100, 6, 32),
    @('BK-1043', 'BVR 618', 'EstateCar', 2, 27680),
    @('BK-1041', 'KMD 305', 'SmallCar', 3, 12690, 26, 83),
    @('BK-1040', 'HPT 751', 'Truck', 3, 32900),
    @('BK-1039', 'JRS 483', 'EstateCar', 4, 18420, 48, 50),
    @('BK-1038', 'VMA 920', 'SmallCar', 5, 8920),
    @('BK-1037', 'TBL 834', 'Truck', 6, 42790, 25, 50),
    @('BK-1036', 'RND 476', 'SmallCar', 7, 13640, 12, 18)
)

$now = [DateTimeOffset]::Now
foreach ($example in $examples) {
    $booking, $plate, $category, $daysAgo, $reading, $hours, $distance = $example
    if ($existing -contains $booking) { continue }
    $start = $now.AddDays(-$daysAgo)
    $delivery = @{
        bookingNumber = $booking
        registrationNumber = $plate
        customerPersonalId = "DEMO-$booking"
        category = $category
        deliveryDate = $start.ToString('o')
        deliveryOdometer = $reading
    }
    Invoke-RestMethod "$api/deliveries" -Method Post -ContentType 'application/json' -Body ($delivery | ConvertTo-Json) | Out-Null
    if ($hours) {
        $return = @{ returnDate = $start.AddHours($hours).ToString('o'); returnOdometer = $reading + $distance }
        Invoke-RestMethod "$api/$booking/return" -Method Post -ContentType 'application/json' -Body ($return | ConvertTo-Json) | Out-Null
    }
    Write-Output "Added $booking"
}
