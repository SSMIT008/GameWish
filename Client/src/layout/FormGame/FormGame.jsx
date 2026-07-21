import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

const FormGame = (properties) => {
    const navigate = useNavigate();
    const [gameTitle, setGameTitle] = useState("");
    const [gameDescription, setGameDescription] = useState("");
    const [gameGenre, setGameGenre] = useState("");
    const [gamePlatform, setGamePlatform] = useState("");
    const [gameStudio, setGameStudio] = useState("");
    const [gamePublisher, setGamePublisher] = useState("");
    const [gameReleaseDate, setGameReleaseDate] = useState("");
    const [gamePrice, setGamePrice] = useState("");
    const [gameImage, setGameImage] = useState(null);
    const [imagePreview, setImagePreview] = useState("");
    const maxReleaseDate = new Date();
    maxReleaseDate.setFullYear(maxReleaseDate.getFullYear() + 10);
    const maxReleaseDateValue = maxReleaseDate.toISOString().split("T")[0];

    useEffect(() => {
        return () => {
            if (imagePreview) {
                URL.revokeObjectURL(imagePreview);
            }
        };
    }, [imagePreview]);

    const handleImageChange = (event) => {
        const selectedImage = event.target.files?.[0] ?? null;
        if (imagePreview) {
            URL.revokeObjectURL(imagePreview);
        }
        setGameImage(selectedImage);
        setImagePreview(selectedImage ? URL.createObjectURL(selectedImage) : "");
    };

    const submit = async (event) => {
        event.preventDefault();
        if (!gameTitle.trim() || !gameDescription.trim() || !gameGenre || !gamePlatform || !gameStudio.trim() || !gamePublisher.trim() || !gameReleaseDate || gamePrice === "") { return; }
        await properties.addGame(gameTitle.trim(), gameDescription.trim(), gameGenre, gamePlatform, gameStudio.trim(), gamePublisher.trim(), gameReleaseDate, Number(gamePrice), gameImage);
    };

    return (
        <div className="game-form">
            <form id="gameForm" onSubmit={submit}>
                <div className="mb-3">
                    <label className="form-label" htmlFor="gameTitle">Enter Game Title:</label>
                    <input id="gameTitle" className="form-control" type="text" value={gameTitle} maxLength={70} required onChange={(event) => setGameTitle(event.target.value)} />
                </div>

                <div className="mb-3">
                    <label className="form-label" htmlFor="gameDescription">Enter Game Description:</label>
                    <textarea id="gameDescription" className="form-control" rows={3} value={gameDescription} maxLength={300} required onChange={(event) => setGameDescription(event.target.value)} />
                </div>

                <div className="mb-3">
                    <label className="form-label" htmlFor="gameGenre">Game Genre:</label>
                    <select id="gameGenre" className="form-select" value={gameGenre} required onChange={(event) => setGameGenre(event.target.value)}>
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
                    <label className="form-label" htmlFor="gamePlatform">Game Platform:</label>
                    <select id="gamePlatform" className="form-select" value={gamePlatform} required onChange={(event) => setGamePlatform(event.target.value)}>
                        <option value="">Select Platform</option>
                        <option value="PC">PC</option>
                        <option value="PlayStation">PlayStation</option>
                        <option value="Xbox">Xbox</option>
                        <option value="NintendoSwitch">Nintendo Switch</option>
                    </select>
                </div>

                <div className="mb-3">
                    <label className="form-label" htmlFor="gameStudio">Enter Game Studio:</label>
                    <input id="gameStudio" className="form-control" type="text" value={gameStudio} maxLength={50} required onChange={(event) => setGameStudio(event.target.value)} />
                </div>

                <div className="mb-3">
                    <label className="form-label" htmlFor="gamePublisher">Enter Game Publisher:</label>
                    <input id="gamePublisher" className="form-control" type="text" value={gamePublisher} maxLength={50} required onChange={(event) => setGamePublisher(event.target.value)} />
                </div>

                <div className="mb-3">
                    <label className="form-label" htmlFor="gameReleaseDate">Enter Game Release Date:</label>
                    <input id="gameReleaseDate" className="form-control" type="date" value={gameReleaseDate} min="1958-10-18" max={maxReleaseDateValue} required onChange={(event) => setGameReleaseDate(event.target.value)} />
                </div>

                <div className="mb-3">
                    <label className="form-label" htmlFor="gamePrice">Enter Game Price:</label>
                    <input id="gamePrice" className="form-control" type="number" step="0.01" min="0" max="999.99" value={gamePrice} required onChange={(event) => setGamePrice(event.target.value)} />
                </div>

                <div className="mb-3">
                    <label className="form-label" htmlFor="gameImage">Select Game Image:</label>
                    <input id="gameImage" className="form-control" type="file" accept="image/png,image/jpeg,image/webp" onChange={handleImageChange} />
                </div>

                {imagePreview && (
                    <div className="text-center mb-3">
                        <img className="game-image-preview" src={imagePreview} alt="Selected game preview" />
                    </div>
                )}

                <div className="form-actions">
                    <button className="btn btn-secondary-custom" type="button" onClick={() => navigate("/")}>Back</button>
                    <button className="btn btn-primary-custom" type="submit">Add Game</button>
                </div>
            </form>
        </div>
    );
};

export default FormGame;