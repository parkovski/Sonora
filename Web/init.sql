-- vim: set ft=pgsql:

CREATE TABLE IF NOT EXISTS users(
  id serial PRIMARY KEY,
  name text NOT NULL,
  email text,
  avatar_url text,
  pwhash text,
  verified boolean NOT NULL DEFAULT FALSE
);
CREATE UNIQUE INDEX IF NOT EXISTS users_lower_idx ON users(lower(name));
CREATE UNIQUE INDEX IF NOT EXISTS users_email_idx ON users(lower(email));

CREATE TABLE IF NOT EXISTS instruments(
  id serial PRIMARY KEY,
  name text NOT NULL,
  publisher text,
  preview_img_path text,
  preview_track_path text
);
CREATE INDEX IF NOT EXISTS instruments_lower_idx
  ON instruments(lower(name));
CREATE INDEX IF NOT EXISTS instruments_publisher_idx
  ON instruments(lower(publisher));

CREATE TABLE IF NOT EXISTS preset_packs(
  id serial PRIMARY KEY,
  name text NOT NULL,
  author integer REFERENCES users(id),
  archive_path text NOT NULL,
  preview_img_path text,
  preview_track_path text,
  instrument integer REFERENCES instruments(id)
);
CREATE INDEX IF NOT EXISTS preset_packs_lower_idx
  ON preset_packs(lower(name));
CREATE INDEX IF NOT EXISTS preset_packs_author_idx ON preset_packs(author);
CREATE INDEX IF NOT EXISTS preset_packs_instrument_idx
  ON preset_packs(instrument);
