using System.Numerics;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/maks_vichkutkin98_gmail_com", (string? x, string? y) => {
    if(!BigInteger.TryParse(x, NumberStyles.None, CultureInfo.InvariantCulture, out BigInteger ix) 
        || !BigInteger.TryParse(y, NumberStyles.None, CultureInfo.InvariantCulture, out BigInteger iy)){
        return "NaN";
    }
    if(ix<=0 || iy<=0){
        return "NaN";
    }

    var lcm = (ix * iy) / Gcd(ix, iy);
    return lcm.ToString();
});

static BigInteger Gcd(BigInteger a, BigInteger b){
    while(b!=0){
        (a, b) = (b, a%b);
    }
    return a;
}

app.Run();
