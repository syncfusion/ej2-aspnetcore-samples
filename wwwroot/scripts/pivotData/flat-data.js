// Deterministic relational records so that sample renders are repeatable.
function generateFlatData(count) {
    if (count === undefined) { count = 5000; }
    var countries = ['Canada', 'France', 'Germany', 'United States', 'United Kingdom', 'Australia'];
    var categories = {
        Bikes: ['Mountain Bikes', 'Road Bikes', 'Touring Bikes'],
        Accessories: ['Helmets', 'Tires and Tubes', 'Lights'],
        Clothing: ['Jerseys', 'Gloves', 'Shorts']
    };
    var sources = ['Online', 'Retail', 'Wholesale'];
    var categoryNames = Object.keys(categories);
    var data = [];
    for (var i = 0; i < count; i++) {
        var category = categoryNames[i % categoryNames.length];
        var products = categories[category];
        var units = (i * 7) % 25 + 1;
        var price = ((i * 13) % 90) + 10;
        data.push({
            OrderID: 10000 + i,
            Year: 'FY ' + (2021 + (i % 4)),
            Quarter: 'Q' + ((i % 4) + 1),
            Country: countries[i % countries.length],
            Category: category,
            Product: products[i % products.length],
            Source: sources[i % sources.length],
            Units: units,
            Amount: units * price
        });
    }
    return data;
}
