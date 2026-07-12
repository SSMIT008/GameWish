import React from "react";

const RowTableGame = (properties) => {
    return (
        <tr onClick={() => { properties.deleteGame(properties.id) }}>
            <th>{properties.id}</th>
            <th>{properties.title}</th>
            <th>{properties.description}</th>
            <th>{properties.genre}</th>
            <th>{properties.platform}</th>
            <th>{properties.studio}</th>
            <th>{properties.publisher}</th>
            <th>{properties.releaseDate}</th>
            <th>{properties.price}</th>
        </tr>
    )
}

export default RowTableGame;