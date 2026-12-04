CREATE TABLE IF NOT EXISTS users
(
    user_id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_name varchar NOT NULL UNIQUE,
    password_hash varchar NOT NULL,
    email varchar,
    is_admin boolean NOT NULL DEFAULT false,
    token varchar UNIQUE
);

CREATE TABLE IF NOT EXISTS entries
(
    entry_id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    creator_id int NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    title varchar NOT NULL,
    type varchar NOT NULL CHECK(type IN('movie','series','game')),
    description varchar,
    release_year int CHECK(release_year > 0),
    age_restriction int NOT NULL CHECK(age_restriction IN(0, 6, 12, 16, 18))
);

CREATE TABLE IF NOT EXISTS entry_genres
(
    entry_id int NOT NULL REFERENCES entries(entry_id) ON DELETE CASCADE,
    genre varchar NOT NULL,
    PRIMARY KEY(entry_id,genre)
);

CREATE TABLE IF NOT EXISTS ratings
(
    rating_id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    creator_user_id int NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    rated_entry_id int NOT NULL REFERENCES entries(entry_id) ON DELETE CASCADE,
    stars int NOT NULL CHECK(stars IN (1,2,3,4,5)),
    comment varchar,
    created_on timestamp NOT NULL DEFAULT now(),
    confirmed boolean NOT NULL DEFAULT false,
    UNIQUE(creator_user_id,rated_entry_id)
);
CREATE TABLE IF NOT EXISTS likes
(
    rating_id int REFERENCES ratings(rating_id) ON DELETE CASCADE,
    user_id int REFERENCES users(user_id) ON DELETE CASCADE,
    PRIMARY KEY(rating_id, user_id)
);

CREATE TABLE IF NOT EXISTS favorites
(
    user_id int  REFERENCES users(user_id) ON DELETE CASCADE,
    entry_id int REFERENCES entries(entry_id) ON DELETE CASCADE,
    PRIMARY KEY(user_id,entry_id)
);