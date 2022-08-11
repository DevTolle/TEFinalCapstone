<template>
  <div class="deck">
    <h3>Decks:</h3>
    <div 
      v-for="deck of listOfDecks"
      v-bind:key="deck.deckId"
      class="card"
      
    >
      <h4 class="card-title">{{ deck.deckName }}</h4>
      <button
        type="button"
        class="btn-primary"
        v-on:click="goToStudySession(deck.deckID)"
      >
        View Flash Card
      </button>
    </div>
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";

export default {
  name: "deckList",
  data() {
    return {
      listOfDecks: [],
    };
  },


  created() {
    DeckService.getAllDecksByUserId().then((response) => {
      if (response.status == 200) {
        this.listOfDecks = response.data;
      }
    });
  },

  methods: {
    goToStudySession(deckId) {
      this.$router.push({ name: "getCardsByDeck", params: { id: deckId } });
    }
  },
};
</script>

<style>
.deck{
  /* width: 100vw; */
  width: 100%;
  max-width: 100vw;
}

.deck > h3 {
  background-color: #48483A;
  width:fit-content;
  margin-bottom: 20px;
  /* flex-grow: 1; */
}

.card {
  background: black;
  display:inline-flex;
  /* justify-content: space-between;
  align-content: space-around; */
  margin: 20px 20px 20px 0px;
  min-width: 200px;
  flex-grow: 1;
  /* flex:flex-grow ; */

       /* top | right | bottom | left */
/* margin: 2px 1em 0 auto; */
}

.card-title{
  text-align: center;
}

.btn btn-primary{

}

</style>