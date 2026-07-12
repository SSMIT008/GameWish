import axios from 'axios';
import React, { useState, useEffect } from "react";
import TableGames from "./layout/TableGames/TableGames";
import FormGame from "./layout/FormGame/FormGame";

const baseApiUrl = process.env.REACT_APP_API_URL;
const url = `${baseApiUrl}/games`;

const App = () => {
  const [games, setGames] = useState([]);

  useEffect(() => {
    axios.get(url).then(res => setGames(res.data));
  }, []);

  const addGame = async (gameTitle, gameDescription,
    gameGenre, gamePlatform, gameStudio,
    gamePublisher, gameReleaseDate, gamePrice) => {
    const item = {
      title: gameTitle,
      description: gameDescription,
      genre: gameGenre,
      platform: gamePlatform,
      studio: gameStudio,
      publisher: gamePublisher,
      releaseDate: gameReleaseDate,
      price: Number(gamePrice)
    }
    const response = await axios.post(url, item);
    setGames(currentGames => [
      ...currentGames,
      response.data
    ]);
  }

  const deleteGame = async (id) => {
    await axios.delete(`${url}/${id}`);
    setGames(currentGames =>
      currentGames.filter(item => item.id !== id));
  }

  return (
    <div className="container mt-3">
      <div className="card">
        <div className="card-header">
          <h1>My Game Wishlist</h1>
        </div>

        <div className="card-body">
          <TableGames
            games={games}
            deleteGame={deleteGame}
          />
          <FormGame addGame={addGame} />
        </div>
      </div>
      <footer className="text-center text-muted py-3 border-top mt-4">
        <small>
          © {new Date().getFullYear()} SMIT Studio • GameWish v1.0
        </small>
      </footer>
    </div>
  );
}

export default App;