CREATE TABLE Users (
    Id SERIAL PRIMARY KEY,
    FullName VARCHAR(255) NOT NULL,
    BirthDate DATE NOT NULL,
    Age INTEGER,
    Address TEXT
);