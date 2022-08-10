import axios from 'axios';

export default {
    getCard(id){
        console.log('Click me is working!')
        
        return axios.get(`card/${id}`);
    },

    // getAllCardsByUserId(id){
    //     console.log(axios.get(`user/${id}`));
    //     return axios.get(`user/${id}`);
    // },
    getCardsByDeck(id) {
        console.log(axios.get(`card/deck/${id}`));
        return axios.get(`card/deck/${id}`);
    }
}
