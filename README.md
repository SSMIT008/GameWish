# 🎮 GameWish API

A RESTful ASP.NET Core Web API for managing a personal game library and wishlist.

---

# Project Goal

Develop a RESTful Web API that allows users to manage a personal game library and maintain a wishlist of games they would like to purchase or play.

---

# Functional Requirements

## 1. Add Game to Library

**Method:** `POST`

**Route:**

```
/api/games
```

**Description:**

Adds a new game to the game library.

### Request Body

```json
{
  "title": "Hades II",
  "description": "Battle beyond the Underworld using dark sorcery to take on the Titan of Time.",
  "genre": "Roguelike",
  "platform": "PC",
  "studio": "Supergiant Games",
  "publisher": "Supergiant Games",
  "releaseDate": "2024-05-06",
  "price": 29.99
}
```

### Response

Returns the newly created game including the generated identifier.

```json
{
  "id": "generated-guid",
  "title": "Hades II",
  "description": "...",
  "genre": "Roguelike",
  "platform": "PC",
  "studio": "Supergiant Games",
  "publisher": "Supergiant Games",
  "releaseDate": "2024-05-06",
  "price": 29.99
}
```

---

## 2. Get All Games

**Method:** `GET`

**Route:**

```
/api/games
```

**Description:**

Returns every game available in the game library.

### Returned Properties

- Id
- Title
- Description
- Genre
- Platform
- Studio
- Publisher
- ReleaseDate
- Price
- IsWishlisted

---

## 3. Get Game by Id

**Method:** `GET`

**Route:**

```
/api/games/{id}
```

**Description:**

Returns complete information about a single game.

### Returned Properties

- Id
- Title
- Description
- Genre
- Platform
- Studio
- Publisher
- ReleaseDate
- Price
- IsWishlisted

---

## 4. Add Game to Wishlist

**Method:** `POST`

**Route:**

```
/api/wishlist/{gameId}
```

**Description:**

Adds an existing game from the library to the user's wishlist.

### Response

Returns the wishlist item.

### Returned Properties

- GameId
- Title
- Platform
- ReleaseDate
- Price

---

## 5. Get Wishlist

**Method:** `GET`

**Route:**

```
/api/wishlist
```

**Description:**

Returns every game currently stored in the wishlist.

### Returned Properties

- GameId
- Title
- Platform
- ReleaseDate
- Price

---

## 6. Get Wishlist Game by Id

**Method:** `GET`

**Route:**

```
/api/wishlist/{gameId}
```

**Description:**

Returns a specific game from the wishlist.

### Returned Properties

- GameId
- Title
- Platform
- ReleaseDate
- Price

---

## 7. Remove Game from Wishlist

**Method:** `DELETE`

**Route:**

```
/api/wishlist/{gameId}
```

**Description:**

Removes a game from the wishlist.

---

# Game Model

```text
Id
Title
Description
Genre
Platform
Studio
Publisher
ReleaseDate
Price
```

---

# Wishlist Model

```text
GameId
```

> Wishlist responses include selected game information (Title, Platform, ReleaseDate, Price) for convenience.

---

# Technologies

- C#
- ASP.NET Core Web API
- REST API
- Swagger (OpenAPI)

---

# Roadmap

## Phase 1

- [x] Create ASP.NET Core Web API project
- [x] Configure Swagger
- [ ] Create Game model
- [ ] Create Wishlist model
- [ ] Implement Games endpoints
- [ ] Implement Wishlist endpoints

## Phase 2

- [ ] Entity Framework Core
- [ ] SQL Server
- [ ] Seed game library
- [ ] Request validation
- [ ] Global exception handling

## Phase 3

- [ ] JWT Authentication
- [ ] Search games
- [ ] Filter by genre
- [ ] Filter by platform
- [ ] Pagination
- [ ] Unit tests
- [ ] Integration tests
- [ ] Docker support

---

# Future Enhancements

- Replace Genre and Platform strings with enums.
- Cover Art support.
- Game ratings.
- Release status.
- User accounts.
- Game reviews.