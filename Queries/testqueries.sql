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

INSERT INTO transactions (customer_id, car_id, transactiontype_id,price)
    VALUES
        (1, 1, 1, 455000),
        (1, 2, 2, 380000),
        (2, 3, 2, 280000),
        (3, 1, 2, 350000),
        (4, 4, 1, 465000),
        (5, 5, 2, 325000),
        (6, 6, 1, 425000);