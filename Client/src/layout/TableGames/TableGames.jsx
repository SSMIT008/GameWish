import React from "react";
import RowTableGame from "./components/RowTableGame";

const TableGames = (properties) => {
    return (
        <div className="table-responsive">
            <table className="table table-hover">
                <thead>
                    <tr>
                        <th>Id</th>
                        <th>Title</th>
                        <th>Description</th>
                        <th>Genre</th>
                        <th>Platform</th>
                        <th>Studio</th>
                        <th>Publisher</th>
                        <th>ReleaseDate</th>
                        <th>Price</th>
                    </tr>
                </thead>
                <tbody>
                    {
                        properties.games.map(
                            game =>
                            (<RowTableGame
                                key={game.id}
                                id={game.id}
                                title={game.title}
                                description={game.description}
                                genre={game.genre}
                                platform={game.platform}
                                studio={game.studio}
                                publisher={game.publisher}
                                releaseDate={game.releaseDate}
                                price={game.price}
                                deleteGame={properties.deleteGame}
                            />)
                        )
                    }
                </tbody>
            </table>
        </div>
    );
}

export default TableGames;