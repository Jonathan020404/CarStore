-- Active: 1794991687716@@127.0.0.1@5432@carstoredb
INSERT INTO cities (cityname )
VALUES ('Göteborg'),('Mölndal'),('Kungälv');

INSERT INTO postalcodes (postalcode, city_id) 
VALUES('42215',1),('43325',2),('44435',3);

INSERT INTO addresses (addressline,postalcode_id)
    VALUES
        ('Svingeln 25',1),
        ('Lasarettsvägen 8',2),
        ('Strandvägen 6',3),
        ('Storgatan 26',2),
        ('Hjälmaregatan 15',1),
        ('Ytterbyvägen 12',3);

INSERT INTO customers (firstname, lastname, email, phone, address_id)
    VALUES 
        ('Anna','Olsson','anna@mail.com','072 1223334',1),
        ('Bertil','Persson','bertil@mail.com','076 3334444',2),
        ('Susanne','Eriksson','susanne@mail.com','074 0987654',3),
        ('Nils','Westerberg','nils@mail.com','073 1234567',4),
        ('Lars','Andersson','lars@mail.com','075 0987321',5),
        ('David','Svensson','david@mail.com','077 6543210',6);

INSERT INTO transactiontypes (transactiontype)
    VALUES ('Purchase'), ('Sales');

INSERT INTO fueltypes (fueltypename)
VALUES
('Petrol'),
('Diesel'),
('Electric'),
('Hybrid');
 
INSERT INTO cartypes (cartypename)
VALUES
('Sedan'),
('Hatchback'),
('SUV'),
('Coupe'),
('Pickup'),
('Wagon');

INSERT INTO manufacturers (manufacturerName)
VALUES
('Toyota'),
('Volvo'),
('BMW'),
('Tesla'),
('Volkswagen');


INSERT INTO models (modelname, manufacturer_id)
VALUES
('Corolla', 1),
('RAV4', 1),
('XC60', 2),
('V60', 2),
('320i', 3),
('X5', 3),
('Model 3', 4),
('Model Y', 4),
('Golf', 5),
('Passat', 5);
 
INSERT INTO cars
(
    year,
    color,
    salesprice,
    mileage,
    regnumber,
    doors,
    wintertyres,
    model_id,
    fueltype_id,
    cartype_id
)
VALUES
(2023, 'Black', 285000, 12000, 'ABC123', 4, TRUE, 1, 1, 1),
(2022, 'White', 345000, 18000, 'DEF456', 5, FALSE, 3, 2, 3),
(2024, 'Red', 599000, 5000, 'GHI789', 4, TRUE, 7, 3, 2),
(2023, 'Silver', 419000, 14000, 'JKL321', 5, TRUE, 8, 3, 3),
(2021, 'Blue', 225000, 35000, 'MNO654', 5, FALSE, 9, 1, 4),
(2022, 'Grey', 315000, 27000, 'PQR987', 5, TRUE, 10, 4, 5),
(2020, 'Green', 265000, 42000, 'STU741', 5, TRUE, 4, 2, 5),
(2023, 'Black', 525000, 9000, 'VWX852', 5, TRUE, 6, 2, 6),
(2021, 'White', 239000, 30000, 'YZA963', 4, FALSE, 5, 1, 6),
(2024, 'Blue', 635000, 2000, 'BCD159', 5, TRUE, 8, 4, 2);

INSERT INTO transactions (customer_id, car_id, transactiontype_id,price)
    VALUES
        (1, 1, 1, 285000),
        (1, 2, 2, 300000),
        (2, 3, 2, 450000),
        (3, 1, 2, 225000),
        (4, 4, 1, 419000),
        (5, 5, 2, 225000),
        (6, 6, 1, 315000),
        (6, 7, 2, 200000),
        (5, 8, 2, 525000);