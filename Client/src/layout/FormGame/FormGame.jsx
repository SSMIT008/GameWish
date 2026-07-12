import React, { useState } from "react";

const FormGame = (properties) => {

    const [gameTitle, setGameTitle] = useState("");
    const [gameDescription, setGameDescription] = useState("");
    const [gameGenre, setGameGenre] = useState("");
    const [gamePlatform, setGamePlatform] = useState("");
    const [gameStudio, setGameStudio] = useState("");
    const [gamePublisher, setGamePublisher] = useState("");
    const [gameReleaseDate, setGameReleaseDate] = useState("");
    const [gamePrice, setGamePrice] = useState("");

    const maxReleaseDate = new Date();
    maxReleaseDate.setFullYear(maxReleaseDate.getFullYear() + 10);
    const maxReleaseDateValue = maxReleaseDate.toISOString().split("T")[0];

    const submit = (e) => {
        e.preventDefault();
        if (!gameTitle.trim() ||
            !gameDescription.trim() ||
            !gameGenre ||
            !gamePlatform ||
            !gameStudio.trim() ||
            !gamePublisher.trim() ||
            !gameReleaseDate ||
            gamePrice === ""
        ) {
            return;
        }
        properties.addGame(
            gameTitle.trim(),
            gameDescription.trim(),
            gameGenre,
            gamePlatform,
            gameStudio.trim(),
            gamePublisher.trim(),
            gameReleaseDate,
            Number(gamePrice)
        );
        setGameTitle("");
        setGameDescription("");
        setGameGenre("");
        setGamePlatform("");
        setGameStudio("");
        setGamePublisher("");
        setGameReleaseDate("");
        setGamePrice("");
    };

    return (
        <div>
            <div className="mt-5 mb-5">
                <form onSubmit={submit}>
                    <div className="mb-3">
                        <label className="form-label">Enter Game Title: </label>
                        <input className="form-control" type="text"
                            value={gameTitle}
                            maxLength={70}
                            required
                            onChange={(e) => { setGameTitle(e.target.value) }}
                        />
                    </div>
                    <div className="mb-3">
                        <label className="form-label">Enter Game Description: </label>
                        <textarea className="form-control" rows={3}
                            value={gameDescription}
                            maxLength={300}
                            required
                            onChange={(e) => { setGameDescription(e.target.value) }}
                        ></textarea>
                    </div>
                    <div className="mb-3">
                        <label className="form-label">Game Genre:</label>
                        <select
                            className="form-select"
                            value={gameGenre}
                            required
                            onChange={(e) => setGameGenre(e.target.value)}
                        >
                            <option value="">Select Genre</option>
                            <option value="Action">Action</option>
                            <option value="Adventure">Adventure</option>
                            <option value="RPG">RPG</option>
                            <option value="JRPG">JRPG</option>
                            <option value="Strategy">Strategy</option>
                            <option value="RTS">RTS</option>
                            <option value="TurnBased">Turn-Based</option>
                            <option value="Simulation">Simulation</option>
                            <option value="Survival">Survival</option>
                            <option value="Shooter">Shooter</option>
                            <option value="Platformer">Platformer</option>
                            <option value="Metroidvania">Metroidvania</option>
                            <option value="Roguelike">Roguelike</option>
                            <option value="Puzzle">Puzzle</option>
                            <option value="Racing">Racing</option>
                            <option value="Sports">Sports</option>
                            <option value="Fighting">Fighting</option>
                            <option value="Horror">Horror</option>
                            <option value="Stealth">Stealth</option>
                            <option value="OpenWorld">Open World</option>
                            <option value="MMORPG">MMORPG</option>
                            <option value="Indie">Indie</option>
                        </select>
                    </div>
                    <div className="mb-3">
                        <label className="form-label">Game Platform:</label>
                        <select
                            className="form-select"
                            value={gamePlatform}
                            required
                            onChange={(e) => setGamePlatform(e.target.value)}
                        >
                            <option value="">Select Platform</option>
                            <option value="PC">PC</option>
                            <option value="PlayStation">PlayStation</option>
                            <option value="Xbox">Xbox</option>
                            <option value="NintendoSwitch">Nintendo Switch</option>
                        </select>
                    </div>
                    <div className="mb-3">
                        <label className="form-label">Enter Game Studio: </label>
                        <input className="form-control" type="text"
                            value={gameStudio}
                            maxLength={50}
                            required
                            onChange={(e) => { setGameStudio(e.target.value) }}
                        />
                    </div>
                    <div className="mb-3">
                        <label className="form-label">Enter Game Publisher: </label>
                        <input className="form-control" type="text"
                            value={gamePublisher}
                            maxLength={50}
                            required
                            onChange={(e) => { setGamePublisher(e.target.value) }}
                        />
                    </div>
                    <div className="mb-3">
                        <label className="form-label">Enter Game Release Date: </label>
                        <input
                            type="date"
                            className="form-control"
                            value={gameReleaseDate}
                            min="1958-10-18"
                            max={maxReleaseDateValue}
                            required
                            onChange={(e) => setGameReleaseDate(e.target.value)}
                        />
                    </div>
                    <div className="mb-3">
                        <label className="form-label">Enter Game Price: </label>
                        <input
                            className="form-control"
                            type="number"
                            step="0.01"
                            min="0"
                            max="999.99"
                            value={gamePrice}
                            required
                            onChange={(e) => setGamePrice(e.target.value)}
                        />
                    </div>
                    <div className="mt-4 mb-4">
                        <button className="btn btn-primary" type="submit">
                            Add Game
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
}

export default FormGame;