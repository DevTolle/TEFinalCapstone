<template>
  <div>
      <h1>Deck List</h1>
  </div>
</template>

<script>
import DeckService from '../services/DeckService.js';


export default {
    name: 'deckList',
    data(){
        return {
            listOfDecks: [],
        }
    },
    
    created() {
        DeckService.getAllDecksByUserId()
            .then(response => {
                if(response.status == 200){
                    this.listOfDecks = response.data;
                }
            })
    }

}

</script>

<style>

</style>